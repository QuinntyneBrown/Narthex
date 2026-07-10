import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
} from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { ICON_PATHS, IconName } from './icon-paths';

export type IconSize = 'sm' | 'md' | 'lg';

/**
 * Renders one of the mock's stroked line icons as inline SVG. The path data is a
 * trusted, hard-coded constant (never user input), so it is bypassed past the
 * sanitizer and injected into the SVG-namespaced host element.
 */
@Component({
  selector: 'nrx-icon',
  templateUrl: './icon.component.html',
  styleUrl: './icon.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class IconComponent {
  private readonly sanitizer = inject(DomSanitizer);

  readonly name = input.required<IconName>();
  readonly size = input<IconSize>('md');

  protected readonly paths: () => SafeHtml = computed(() =>
    this.sanitizer.bypassSecurityTrustHtml(ICON_PATHS[this.name()] ?? ICON_PATHS.info),
  );
}
