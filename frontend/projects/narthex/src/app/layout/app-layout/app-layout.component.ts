import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { TopbarComponent } from '../topbar/topbar.component';
import { CurrentGroupService } from '../../shell/current-group.service';

/** Matches a `/groups/:id` detail route (excluding `/groups/new` and `/groups/created`). */
const GROUP_DETAIL_URL = /^\/groups\/(?!new(\/|$)|created(\/|$))[^/]+/;

/**
 * Authenticated app layout, ported from the mock `appShell`: a persistent
 * sidebar, a topbar, and the routed page. The sidebar's group context is driven
 * by {@link CurrentGroupService}, which the current-group resolver populates on
 * group routes; this layout clears it whenever navigation lands anywhere that is
 * not a group-detail route, so the shell never shows a stale group.
 */
@Component({
  selector: 'app-app-layout',
  imports: [RouterOutlet, SidebarComponent, TopbarComponent],
  templateUrl: './app-layout.component.html',
  styleUrl: './app-layout.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppLayoutComponent {
  constructor() {
    const currentGroup = inject(CurrentGroupService);
    inject(Router)
      .events.pipe(
        filter((event): event is NavigationEnd => event instanceof NavigationEnd),
        takeUntilDestroyed(),
      )
      .subscribe((event) => {
        if (!GROUP_DETAIL_URL.test(event.urlAfterRedirects)) {
          currentGroup.clear();
        }
      });
  }
}
