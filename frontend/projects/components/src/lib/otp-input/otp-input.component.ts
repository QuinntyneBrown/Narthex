import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  forwardRef,
  input,
  output,
  signal,
  viewChildren,
} from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

/**
 * Six-digit one-time-code input, ported from the mock `.otp-row` pattern
 * (docs/html-mocks/assets/core.js). Renders one single-character box per digit
 * with auto-advance, backspace-to-previous, arrow navigation, and whole-code
 * paste distribution. Implements ControlValueAccessor so it binds directly to a
 * reactive form control; the model value is the concatenated string.
 */
@Component({
  selector: 'nrx-otp-input',
  templateUrl: './otp-input.component.html',
  styleUrl: './otp-input.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => OtpInputComponent),
      multi: true,
    },
  ],
})
export class OtpInputComponent implements ControlValueAccessor {
  /** Number of digit boxes. The MVP OTP is always six digits (L2-001). */
  readonly length = input(6);
  /** Stable prefix for the per-box `id`/`data-testid` (e.g. `sign-in-code`). */
  readonly idPrefix = input('otp');
  /** Accessible label announced for the whole group. */
  readonly ariaLabel = input('Six-digit verification code');
  /** Id of a describing help element, mirrored into `aria-describedby`. */
  readonly describedBy = input<string | null>(null);

  /** Emits the full code once every box is filled. */
  readonly completed = output<string>();

  protected readonly digits = signal<string[]>(Array<string>(this.length()).fill(''));
  protected readonly disabled = signal(false);

  private readonly boxes = viewChildren<ElementRef<HTMLInputElement>>('box');

  private onChange: (value: string) => void = () => {};
  private onTouched: () => void = () => {};

  protected readonly indexes = (): number[] =>
    Array.from({ length: this.length() }, (_, i) => i);

  protected onInput(index: number, event: Event): void {
    const target = event.target as HTMLInputElement;
    const digit = target.value.replace(/\D/g, '').slice(-1);
    this.setDigit(index, digit);
    target.value = digit;
    if (digit && index < this.length() - 1) {
      this.focusBox(index + 1);
    }
  }

  protected onKeydown(index: number, event: KeyboardEvent): void {
    if (event.key === 'Backspace' && !this.digits()[index] && index > 0) {
      this.focusBox(index - 1);
    } else if (event.key === 'ArrowLeft' && index > 0) {
      event.preventDefault();
      this.focusBox(index - 1);
    } else if (event.key === 'ArrowRight' && index < this.length() - 1) {
      event.preventDefault();
      this.focusBox(index + 1);
    }
  }

  protected onPaste(event: ClipboardEvent): void {
    event.preventDefault();
    const pasted = (event.clipboardData?.getData('text') ?? '').replace(/\D/g, '');
    if (!pasted) {
      return;
    }
    const next = [...this.digits()];
    for (let i = 0; i < this.length(); i++) {
      next[i] = pasted[i] ?? '';
    }
    this.digits.set(next);
    this.emit();
    const firstEmpty = next.findIndex((d) => !d);
    this.focusBox(firstEmpty === -1 ? this.length() - 1 : firstEmpty);
  }

  protected onBlur(): void {
    this.onTouched();
  }

  private setDigit(index: number, digit: string): void {
    const next = [...this.digits()];
    next[index] = digit;
    this.digits.set(next);
    this.emit();
  }

  private emit(): void {
    const value = this.digits().join('');
    this.onChange(value);
    if (value.length === this.length() && !value.includes('')) {
      this.completed.emit(value);
    }
  }

  private focusBox(index: number): void {
    this.boxes()[index]?.nativeElement.focus();
  }

  // --- ControlValueAccessor -------------------------------------------------

  writeValue(value: string | null): void {
    const chars = (value ?? '').replace(/\D/g, '').slice(0, this.length()).split('');
    this.digits.set(
      Array.from({ length: this.length() }, (_, i) => chars[i] ?? ''),
    );
  }

  registerOnChange(fn: (value: string) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled.set(isDisabled);
  }
}
