import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';
import { AUTH_SERVICE } from '@narthex/api';
import { BannerComponent, IconComponent } from '@narthex/components';
import { OtpFlowService } from '../otp-flow.service';

/**
 * Personal-email sign-in screen (L2-001), ported from the `auth-welcome` mock.
 * Requests a one-time code for a syntactically valid personal address, then
 * advances to the code-entry step. There is no password and no corporate SSO
 * option anywhere on this screen (L2-001 c5).
 */
@Component({
  selector: 'app-sign-in',
  imports: [ReactiveFormsModule, BannerComponent, IconComponent],
  templateUrl: './sign-in.component.html',
  styleUrl: './sign-in.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SignInComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AUTH_SERVICE);
  private readonly router = inject(Router);
  private readonly flow = inject(OtpFlowService);

  protected readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
  });

  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);

  protected get email() {
    return this.form.controls.email;
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const email = this.email.value.trim();
    this.submitting.set(true);
    this.error.set(null);

    this.auth.requestCode({ email }).subscribe({
      next: () => {
        this.flow.signInEmail.set(email);
        this.submitting.set(false);
        void this.router.navigate(['/sign-in/code']);
      },
      error: () => {
        this.submitting.set(false);
        this.error.set('We could not send a code right now. Please try again.');
      },
    });
  }
}
