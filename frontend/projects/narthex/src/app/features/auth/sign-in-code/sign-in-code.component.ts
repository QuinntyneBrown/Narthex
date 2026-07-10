import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AUTH_SERVICE, AuthResult, AuthStateService } from '@narthex/api';
import { BannerComponent, IconComponent, OtpInputComponent } from '@narthex/components';
import { OtpFlowService } from '../otp-flow.service';
import { maskEmail } from '../mask-email';

const RESEND_COOLDOWN_SECONDS = 60;

/**
 * Sign-in code-entry screen (L2-001 c2/c3/c4), ported from the `auth-sign-in-code`
 * mock. Confirms the six-digit code and routes onward: unverified users to
 * workspace verification, users without a profile to onboarding, everyone else
 * to their groups. Wrong/expired codes surface a non-specific error that reveals
 * nothing about account existence (L2-001 c3). Resends are blocked for 60s
 * (L2-001 c4).
 */
@Component({
  selector: 'app-sign-in-code',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    OtpInputComponent,
    BannerComponent,
    IconComponent,
  ],
  templateUrl: './sign-in-code.component.html',
  styleUrl: './sign-in-code.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SignInCodeComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AUTH_SERVICE);
  private readonly authState = inject(AuthStateService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly flow = inject(OtpFlowService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly email = this.flow.signInEmail();
  protected readonly maskedEmail = this.email ? maskEmail(this.email) : '';

  protected readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.minLength(6)]],
  });

  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly status = signal<string | null>(null);
  protected readonly resendIn = signal(0);

  constructor() {
    // Reached directly without a pending email (e.g. hard reload): restart the flow.
    if (!this.email) {
      void this.router.navigate(['/sign-in']);
      return;
    }
    this.startCooldown();
  }

  protected submit(): void {
    if (this.form.invalid || !this.email) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.error.set(null);

    this.auth
      .verifyCode({ email: this.email, code: this.form.controls.code.value })
      .subscribe({
        next: (result) => {
          this.authState.applyAuthResult(result);
          this.submitting.set(false);
          void this.router.navigateByUrl(this.destinationFor(result));
        },
        error: () => {
          this.submitting.set(false);
          this.error.set(
            'That code did not work. Check the newest email and try again.',
          );
        },
      });
  }

  protected resend(): void {
    if (this.resendIn() > 0 || !this.email) {
      return;
    }
    this.auth.requestCode({ email: this.email }).subscribe({
      next: () => {
        this.status.set('A new code is on its way to your inbox.');
        this.startCooldown();
      },
      error: () => this.error.set('We could not send a new code right now.'),
    });
  }

  private destinationFor(result: AuthResult): string {
    if (!result.workspaceVerified) {
      return '/onboarding/work-email';
    }
    if (!result.profileComplete) {
      return '/onboarding/profile';
    }
    return this.route.snapshot.queryParamMap.get('returnUrl') ?? '/groups';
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
