import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AUTH_SERVICE } from '@narthex/api';
import {
  BannerComponent,
  IconComponent,
  OnboardingStepsComponent,
} from '@narthex/components';
import { OtpFlowService } from '../../auth/otp-flow.service';

/**
 * Work-email verification — request step (L2-004 c1), ported from the
 * `onboarding-work-email` mock. Sends a one-time code to the work address and
 * records the express, purpose-limited consent to hash-only retention (L2-006,
 * L2-027). This is email OTP, never corporate SSO; the employer is not notified.
 */
@Component({
  selector: 'app-work-email',
  imports: [
    ReactiveFormsModule,
    BannerComponent,
    IconComponent,
    OnboardingStepsComponent,
  ],
  templateUrl: './work-email.component.html',
  styleUrl: './work-email.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WorkEmailComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AUTH_SERVICE);
  private readonly router = inject(Router);
  private readonly flow = inject(OtpFlowService);

  protected readonly form = this.fb.nonNullable.group({
    workEmail: ['', [Validators.required, Validators.email]],
    consent: [false, [Validators.requiredTrue]],
  });

  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);

  protected get workEmail() {
    return this.form.controls.workEmail;
  }

  protected get consent() {
    return this.form.controls.consent;
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    // `consent` is a required UI gate (L2-027); the frozen contract's verify body
    // is the work address only, so it is not sent.
    const workEmail = this.form.getRawValue().workEmail.trim();
    this.submitting.set(true);
    this.error.set(null);

    this.auth.requestWorkCode({ workEmail }).subscribe({
      next: () => {
        this.flow.workEmail.set(workEmail);
        this.submitting.set(false);
        void this.router.navigate(['/onboarding/work-code']);
      },
      error: () => {
        this.submitting.set(false);
        this.error.set('We could not send a workplace code right now. Please try again.');
      },
    });
  }
}
