import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  inject,
  input,
  signal,
} from '@angular/core';
import { IconComponent } from '../icon/icon.component';

/**
 * Read-only value with a copy-to-clipboard button, ported from the mock
 * `.copy-field` pattern. Used for rotating invite links (L2-008). Copies via the
 * async Clipboard API and announces success in a polite live region (L2-037 c3).
 * The value is shown so it can also be selected manually.
 */
@Component({
  selector: 'nrx-copy-field',
  imports: [IconComponent],
  templateUrl: './copy-field.component.html',
  styleUrl: './copy-field.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CopyFieldComponent {
  readonly value = input.required<string>();
  readonly buttonLabel = input('Copy link');
  /** Message announced (and briefly shown) after a successful copy. */
  readonly copiedLabel = input('Copied to clipboard');

  protected readonly copied = signal(false);
  private readonly destroyRef = inject(DestroyRef);

  protected async copy(): Promise<void> {
    try {
      await navigator.clipboard.writeText(this.value());
      this.copied.set(true);
      const handle = setTimeout(() => this.copied.set(false), 2500);
      this.destroyRef.onDestroy(() => clearTimeout(handle));
    } catch {
      // Clipboard unavailable (e.g. insecure context); the value stays visible
      // for manual selection.
    }
  }
}
