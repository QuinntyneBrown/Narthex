import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AUTH_SERVICE, AuthStateService } from '@narthex/api';
import {
  BannerComponent,
  IconComponent,
  OnboardingStepsComponent,
  OtpInputComponent,
} from '@narthex/components';
import { OtpFlowService } from '../../auth/otp-flow.service';
import { maskEmail } from '../../auth/mask-email';

const RESEND_COOLDOWN_SECONDS = 60;

/**
 * Work-email verification — confirm step (L2-004 c2/c3, L2-005), ported from the
 * `onboarding-work-code` mock. On success a workspace membership is created for
 * the address's domain and the reissued token carries the new workspace claim;
 * onboarding then advances to the profile step. Wrong/expired codes fail with a
 * non-specific error and create no membership (L2-004 c3).
 */
@Component({
  selector: 'app-work-code',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    OtpInputComponent,
    BannerComponent,
    IconComponent,
    OnboardingStepsComponent,
  ],
  templateUrl: './work-code.component.html',
  styleUrl: './work-code.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WorkCodeComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AUTH_SERVICE);
  private readonly authState = inject(AuthStateService);
  private readonly router = inject(Router);
  private readonly flow = inject(OtpFlowService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly workEmail = this.flow.workEmail();
  protected readonly maskedEmail = this.workEmail ? maskEmail(this.workEmail) : '';
  protected readonly domain = this.workEmail?.split('@')[1] ?? 'your workplace';

  protected readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.minLength(6)]],
  });

  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly status = signal<string | null>(null);
  protected readonly resendIn = signal(0);

  constructor() {
    if (!this.workEmail) {
      void this.router.navigate(['/onboarding/work-email']);
      return;
    }
    this.startCooldown();
  }

  protected submit(): void {
    if (this.form.invalid || !this.workEmail) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.error.set(null);

    this.auth
      .verifyWorkCode({ workEmail: this.workEmail, code: this.form.controls.code.value })
      .subscribe({
        next: (result) => {
          // The confirm re-issues the token with the workspace_id claim (L2-004 c2).
          this.authState.applyAuthResult(result);
          this.submitting.set(false);
          void this.router.navigate(['/onboarding/profile']);
        },
        error: () => {
          this.submitting.set(false);
          this.error.set(
            'The previous code did not match. Use the newest email and check all six digits. No workplace details were saved.',
          );
        },
      });
  }

  protected resend(): void {
    if (this.resendIn() > 0 || !this.workEmail) {
      return;
    }
    this.auth.requestWorkCode({ workEmail: this.workEmail }).subscribe({
      next: () => {
        this.status.set('A new workplace code is on its way. Only the newest code will work.');
        this.startCooldown();
      },
      error: () => this.error.set('We could not send a new code right now.'),
    });
  }

  private startCooldown(): void {
    this.resendIn.set(RESEND_COOLDOWN_SECONDS);
    const handle = setInterval(() => {
      this.resendIn.update((value) => Math.max(0, value - 1));
      if (this.resendIn() === 0) {
        clearInterval(handle);
      }
    }, 1000);
    this.destroyRef.onDestroy(() => clearInterval(handle));
  }
}
