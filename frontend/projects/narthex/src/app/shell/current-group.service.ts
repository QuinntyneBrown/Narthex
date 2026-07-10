import { Injectable, computed, signal } from '@angular/core';
import { GroupRole, GroupSummary } from '@narthex/domain';

/**
 * Holds the group the user is currently viewing so the app shell (sidebar) can
 * reflect real route-resolved state instead of a hardcoded context. Set by the
 * current-group resolver on `/groups/:id` routes and cleared when the user
 * navigates away from a group. When null, the sidebar shows only workspace and
 * account navigation.
 */
@Injectable({ providedIn: 'root' })
export class CurrentGroupService {
  readonly group = signal<GroupSummary | null>(null);

  /** True only while viewing a group whose caller role is Steward (L2-010 c2). */
  readonly isSteward = computed(() => this.group()?.role === GroupRole.Steward);

  set(group: GroupSummary): void {
    this.group.set(group);
  }

  clear(): void {
    this.group.set(null);
  }
}
