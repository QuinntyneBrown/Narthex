import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { IconComponent } from '../icon/icon.component';
import { IconName } from '../icon/icon-paths';

export type BannerKind = 'sage' | 'info' | 'warning' | 'error' | 'plum';

/**
 * Inline informational banner, ported from the mock `.banner` family. Used for
 * the privacy reassurances and the non-specific error notices on the auth and
 * onboarding screens. Body text is projected so callers can include links.
 * Error banners expose `role="alert"` so they are announced (L2-037 c3).
 */
@Component({
  selector: 'nrx-banner',
  imports: [IconComponent],
  templateUrl: './banner.component.html',
  styleUrl: './banner.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BannerComponent {
  readonly kind = input<BannerKind>('sage');
  readonly heading = input<string>('');
  /** Overrides the icon; otherwise one is chosen from the kind. */
  readonly icon = input<IconName | null>(null);

  protected readonly resolvedIcon = computed<IconName>(() => {
    const override = this.icon();
    if (override) {
      return override;
    }
    switch (this.kind()) {
      case 'warning':
      case 'error':
        return 'warning';
      case 'info':
        return 'info';
      default:
        return 'shield';
    }
  });

  protected readonly isAlert = computed(() => this.kind() === 'error');
}
