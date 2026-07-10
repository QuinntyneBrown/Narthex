import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { BrandComponent, IconComponent } from '@narthex/components';
import { CurrentGroupService } from '../../shell/current-group.service';

/**
 * App sidebar, ported from the mock `sidebar()` helper. The group navigation
 * (Overview / Gatherings) and the Steward-only management section (Members /
 * Group settings) appear only while viewing a group, driven by
 * {@link CurrentGroupService} (route-resolved), and the Steward section shows
 * only when the caller's role in that group is Steward (L2-010 c2). Workspace and
 * account navigation are always present.
 */
@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive, BrandComponent, IconComponent],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SidebarComponent {
  private readonly currentGroup = inject(CurrentGroupService);

  readonly workspaceName = input('Northwind Aerospace');
  readonly workspaceGlyph = input('NA');
  readonly userName = input('Priya B.');
  readonly userInitials = input('PB');

  protected readonly group = this.currentGroup.group;
  protected readonly isSteward = this.currentGroup.isSteward;

  protected readonly workspaceSubtitle = computed(() => {
    const group = this.group();
    return group ? `${group.name} · ${group.role}` : 'All groups';
  });
}
