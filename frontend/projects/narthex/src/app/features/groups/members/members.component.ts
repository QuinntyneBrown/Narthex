import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { GROUPS_SERVICE } from '@narthex/api';
import { GroupRole, Member } from '@narthex/domain';
import { BannerComponent, IconComponent } from '@narthex/components';
import { CurrentGroupService } from '../../../shell/current-group.service';

/**
 * Members roster (L2-010), ported from the `members` mock. Read path only: lists
 * the active members with their role, marks the caller's own row, and surfaces
 * the last-steward invariant. Steward-only controls (promote/remove) render for
 * Stewards but are disabled here — they are wired to routes 16/17 in Week 3.
 */
@Component({
  selector: 'app-members',
  imports: [DatePipe, RouterLink, BannerComponent, IconComponent],
  templateUrl: './members.component.html',
  styleUrl: './members.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MembersComponent {
  private readonly groups = inject(GROUPS_SERVICE);
  private readonly currentGroup = inject(CurrentGroupService);

  protected readonly groupId = inject(ActivatedRoute).snapshot.paramMap.get('id') ?? '';

  protected readonly loading = signal(true);
  protected readonly failed = signal(false);
  protected readonly members = signal<Member[]>([]);

  protected readonly GroupRole = GroupRole;
  protected readonly isSteward = this.currentGroup.isSteward;

  protected readonly stewardCount = computed(
    () => this.members().filter((m) => m.role === GroupRole.Steward).length,
  );
  protected readonly memberCount = computed(
    () => this.members().filter((m) => m.role === GroupRole.Member).length,
  );

  constructor() {
    this.groups.getMembers(this.groupId).subscribe({
      next: (members) => {
        this.members.set(members);
        this.loading.set(false);
      },
      error: () => {
        this.failed.set(true);
        this.loading.set(false);
      },
    });
  }

  protected initials(displayName: string): string {
    return displayName
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map((part) => part[0]?.toUpperCase() ?? '')
      .join('');
  }
}
