import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { IconComponent, IconName } from '@narthex/components';

/**
 * Generic placeholder for feature routes that are scaffolded in Week 1 but built
 * out in later weeks. Its heading/description/icon are bound from route `data`
 * via the router's component input binding, so the full route map is navigable
 * and every real screen has a clear insertion point.
 */
@Component({
  selector: 'app-placeholder-page',
  imports: [IconComponent],
  templateUrl: './placeholder-page.component.html',
  styleUrl: './placeholder-page.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PlaceholderPageComponent {
  readonly heading = input('Coming soon');
  readonly description = input('This screen is scheduled for a later milestone.');
  readonly eyebrow = input('Northwind Aerospace workspace');
  readonly icon = input<IconName>('grid');
}
