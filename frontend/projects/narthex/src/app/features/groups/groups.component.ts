import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GROUPS_SERVICE } from '@narthex/api';
import { GroupRole, GroupSummary } from '@narthex/domain';
import { BannerComponent, IconComponent } from '@narthex/components';
import { CurrentGroupService } from '../../shell/current-group.service';

/**
 * Groups landing (L2-007), ported from the `workspace-groups` mock. Lists the
 * groups the user has joined from GET /api/workspaces/me/groups. Groups only ever
 * appear here after accepting a private invite — there is no workplace directory
 * (D6). Shows a loading, empty, or non-blocking error state as appropriate.
 */
@Component({
  selector: 'app-groups',
  imports: [RouterLink, BannerComponent, IconComponent],
  templateUrl: './groups.component.html',
  styleUrl: './groups.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GroupsComponent {
  private readonly groups = inject(GROUPS_SERVICE);

  protected readonly loading = signal(true);
  protected readonly failed = signal(false);
  protected readonly items = signal<GroupSummary[]>([]);
  protected readonly hasGroups = computed(() => this.items().length > 0);

  protected readonly GroupRole = GroupRole;

  constructor() {
    // The all-groups list has no single current group; clear the shell context.
    inject(CurrentGroupService).clear();

    this.groups.getMyGroups().subscribe({
      next: (groups) => {
        this.items.set(groups);
        this.loading.set(false);
      },
      error: () => {
        this.failed.set(true);
        this.loading.set(false);
      },
    });
  }
}
