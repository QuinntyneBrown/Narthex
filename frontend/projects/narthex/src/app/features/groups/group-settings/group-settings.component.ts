import {
  ChangeDetectionStrategy,
  Component,
  effect,
  inject,
  input,
  signal,
} from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { GROUPS_SERVICE } from '@narthex/api';
import { GroupOverview } from '@narthex/domain';
import { BannerComponent, CopyFieldComponent, IconComponent } from '@narthex/components';

const TIMEZONES = [
  'America/Toronto',
  'America/Vancouver',
  'America/Edmonton',
  'America/Halifax',
  'Europe/London',
];

/**
 * Group settings (L2-007, L2-008, L2-013), ported from the `group-settings` mock.
 * Stewards can edit the name/timezone (PUT), rotate the invite link (POST —
 * invalidating the previous one immediately), and leave the group (blocked with a
 * 409 while last Steward). The confirmation dialog components arrive in Week 3; a
 * plain confirm suffices for now.
 */
@Component({
  selector: 'app-group-settings',
  imports: [ReactiveFormsModule, BannerComponent, CopyFieldComponent, IconComponent],
  templateUrl: './group-settings.component.html',
  styleUrl: './group-settings.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GroupSettingsComponent {
  private readonly fb = inject(FormBuilder);
  private readonly groups = inject(GROUPS_SERVICE);
  private readonly router = inject(Router);

  /** Resolved by the current-group resolver and bound via component input binding. */
  readonly overview = input<GroupOverview | null>(null);

  protected readonly groupId = inject(ActivatedRoute).snapshot.paramMap.get('id') ?? '';

  protected readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    timezone: [TIMEZONES[0], Validators.required],
  });

  protected readonly timezones = signal<string[]>(TIMEZONES);
  protected readonly saving = signal(false);
  protected readonly savedMessage = signal<string | null>(null);
  protected readonly rotatedUrl = signal<string | null>(null);
  protected readonly leaveError = signal<string | null>(null);
  protected readonly generalError = signal<string | null>(null);

  constructor() {
    // Seed the form from the resolved group once it arrives, without clobbering edits.
    effect(() => {
      const group = this.overview();
      if (group && this.form.pristine) {
        this.timezones.set([...new Set([group.timezone, ...TIMEZONES])]);
        this.form.setValue({ name: group.name, timezone: group.timezone });
      }
    });
  }

  protected get name() {
    return this.form.controls.name;
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    this.saving.set(true);
    this.savedMessage.set(null);
    this.generalError.set(null);

    this.groups
      .updateGroup(this.groupId, { name: value.name.trim(), timezone: value.timezone })
      .subscribe({
        next: () => {
          this.saving.set(false);
          this.savedMessage.set('Group settings saved.');
          this.form.markAsPristine();
        },
        error: () => {
          this.saving.set(false);
          this.generalError.set('We could not save your changes. Please try again.');
        },
      });
  }

  protected rotateInvite(): void {
    this.groups.rotateInvite(this.groupId).subscribe({
      next: (link) => this.rotatedUrl.set(link.url),
      error: () => this.generalError.set('We could not rotate the invite link right now.'),
    });
  }

  protected leaveGroup(): void {
    const confirmed = confirm(
      'Leave this group? You will lose access to its gatherings and content.',
    );
    if (!confirmed) {
      return;
    }
    this.leaveError.set(null);
    this.groups.leaveGroup(this.groupId).subscribe({
      next: () => void this.router.navigate(['/groups']),
      error: (error: unknown) => {
        const message =
          error instanceof HttpErrorResponse && error.status === 409
            ? (error.error?.message ??
              'Promote another Steward before leaving — a group must always keep one.')
            : 'We could not process that right now. Please try again.';
        this.leaveError.set(message);
      },
    });
  }
}
