import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CreateGatheringRequest, GROUPS_SERVICE } from '@narthex/api';
import { LocationType, RecurrencePreset } from '@narthex/domain';
import { BannerComponent, IconComponent } from '@narthex/components';
import { CurrentGroupService } from '../../../shell/current-group.service';
import { GroupCreationStore } from '../group-creation.store';

const TIMEZONES = [
  'America/Toronto',
  'America/Vancouver',
  'America/Edmonton',
  'America/Halifax',
  'Europe/London',
];

/**
 * Create-group screen (L2-007), ported from the `create-group` mock. Creates a
 * group and, optionally, its first gathering in the same flow so setup completes
 * in ≤2 screens (L2-007 c2). Visibility is always Unlisted and never offered
 * (D6). The quick first-gathering supports the zero-config presets; the full
 * recurrence editor (WeeklyOn/Custom) is the standalone gathering screen (Week 3).
 */
@Component({
  selector: 'app-create-group',
  imports: [ReactiveFormsModule, RouterLink, BannerComponent, IconComponent],
  templateUrl: './create-group.component.html',
  styleUrl: './create-group.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CreateGroupComponent {
  private readonly fb = inject(FormBuilder);
  private readonly groups = inject(GROUPS_SERVICE);
  private readonly router = inject(Router);
  private readonly store = inject(GroupCreationStore);

  protected readonly timezones = TIMEZONES;
  protected readonly RecurrencePreset = RecurrencePreset;
  protected readonly LocationType = LocationType;

  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    name: ['Morning Prayer at Northwind', [Validators.required, Validators.maxLength(100)]],
    timezone: [TIMEZONES[0], Validators.required],
    includeFirstGathering: [true],
    gathering: this.fb.nonNullable.group({
      title: ['Morning Prayer', Validators.required],
      recurrencePreset: [RecurrencePreset.MonWedFri, Validators.required],
      firstDate: [this.today(), Validators.required],
      startTimeLocal: ['07:40', Validators.required],
      durationMinutes: [30, [Validators.required, Validators.min(5)]],
      locationType: [LocationType.Hybrid, Validators.required],
      room: ['Boardroom 4C'],
      meetingUrl: ['https://meet.example.com/northwind-morning'],
    }),
  });

  constructor() {
    inject(CurrentGroupService).clear();
    this.applyLocationValidators(this.gathering.controls.locationType.value);

    this.form.controls.includeFirstGathering.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe((include) => (include ? this.gathering.enable() : this.gathering.disable()));

    this.gathering.controls.locationType.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe((type) => this.applyLocationValidators(type));
  }

  protected get name() {
    return this.form.controls.name;
  }

  protected get gathering() {
    return this.form.controls.gathering;
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const request = {
      name: value.name.trim(),
      timezone: value.timezone,
      ...(value.includeFirstGathering
        ? { firstGathering: this.buildGathering(value.timezone) }
        : {}),
    };

    this.submitting.set(true);
    this.error.set(null);

    this.groups.createGroup(request).subscribe({
      next: (created) => {
        this.store.lastCreated.set(created);
        this.submitting.set(false);
        void this.router.navigate(['/groups/created']);
      },
      error: () => {
        this.submitting.set(false);
        this.error.set('We could not create the group right now. Please try again.');
      },
    });
  }

  private buildGathering(timezone: string): CreateGatheringRequest {
    const g = this.gathering.getRawValue();
    const isVirtual = g.locationType !== LocationType.InPerson;
    const hasRoom = g.locationType !== LocationType.Virtual;
    return {
      title: g.title.trim(),
      recurrencePreset: g.recurrencePreset,
      firstDate: g.firstDate,
      startTimeLocal: g.startTimeLocal,
      timezone,
      durationMinutes: g.durationMinutes,
      locationType: g.locationType,
      ...(hasRoom && g.room.trim() ? { room: g.room.trim() } : {}),
      ...(isVirtual ? { meetingUrl: g.meetingUrl.trim() } : {}),
    };
  }

  /** Room is required except for Virtual; a meeting URL is required (https) for Virtual/Hybrid (L2-014 c3/c4). */
  private applyLocationValidators(type: LocationType): void {
    const room = this.gathering.controls.room;
    const url = this.gathering.controls.meetingUrl;

    room.setValidators(type === LocationType.Virtual ? [] : [Validators.required]);
    url.setValidators(
      type === LocationType.InPerson
        ? []
        : [Validators.required, Validators.pattern(/^https:\/\/.+/)],
    );

    room.updateValueAndValidity({ emitEvent: false });
    url.updateValueAndValidity({ emitEvent: false });
  }

  private today(): string {
    return new Date().toISOString().slice(0, 10);
  }
}
