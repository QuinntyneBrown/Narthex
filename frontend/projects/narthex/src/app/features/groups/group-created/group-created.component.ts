import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { BannerComponent, CopyFieldComponent, IconComponent } from '@narthex/components';
import { CurrentGroupService } from '../../../shell/current-group.service';
import { GroupCreationStore } from '../group-creation.store';

/**
 * Group-created confirmation (L2-007 c1, L2-008), ported from the `group-created`
 * mock. Surfaces the new group's rotating invite link with a copy action and a
 * summary. Reads the just-created group from the creation store; on a direct load
 * with no pending creation it returns to the groups list.
 */
@Component({
  selector: 'app-group-created',
  imports: [RouterLink, BannerComponent, CopyFieldComponent, IconComponent],
  templateUrl: './group-created.component.html',
  styleUrl: './group-created.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GroupCreatedComponent {
  private readonly router = inject(Router);

  protected readonly created = inject(GroupCreationStore).lastCreated;

  constructor() {
    inject(CurrentGroupService).clear();
    if (!this.created()) {
      void this.router.navigate(['/groups']);
    }
  }
}
