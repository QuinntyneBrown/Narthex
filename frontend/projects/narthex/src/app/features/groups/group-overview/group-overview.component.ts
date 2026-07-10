import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GroupOverview } from '@narthex/domain';
import { BannerComponent, IconComponent } from '@narthex/components';

/**
 * Minimal group overview (L2-017), ported from the `group-overview` mock. Shows
 * the next gathering, the count attending it, and any recent cancellation. The
 * calendar strip, occurrence list, and RSVP controls arrive in Week 3.
 *
 * `overview` is resolved by {@link currentGroupResolver} and bound via the
 * router's component input binding; when it is null (nonexistent, cross-workspace,
 * or removed — a generic 404, L2-035) the page renders the neutral unavailable
 * state that never names a group.
 */
@Component({
  selector: 'app-group-overview',
  imports: [RouterLink, BannerComponent, IconComponent],
  templateUrl: './group-overview.component.html',
  styleUrl: './group-overview.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GroupOverviewComponent {
  readonly overview = input<GroupOverview | null>(null);
}
