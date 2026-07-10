import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';

/**
 * Narthex wordmark, ported from the mock `brand()` helper. The mark is drawn
 * purely with borders and pseudo-elements. On dark surfaces (sidebar, auth
 * story) the `onDark` variant lightens the clay accent.
 */
@Component({
  selector: 'nrx-brand',
  imports: [RouterLink],
  templateUrl: './brand.component.html',
  styleUrl: './brand.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BrandComponent {
  /** Router path the wordmark links to. */
  readonly link = input('/');
  /** Use the lighter accent tuned for dark backgrounds. */
  readonly onDark = input(false);
}
