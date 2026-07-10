import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AUTH_SERVICE, AuthStateService } from '@narthex/api';
import {
  BannerComponent,
  IconComponent,
  OnboardingStepsComponent,
} from '@narthex/components';

const FALLBACK_TIMEZONES = [
  'America/Toronto',
  'America/Vancouver',
  'America/New_York',
  'America/Chicago',
  'America/Denver',
  'America/Los_Angeles',
  'Europe/London',
];

/**
 * Version identifier for the express-consent text rendered on this screen. Sent
 * with the profile so the backend can record exactly which wording was agreed to
 * (L2-027 c3). Bump this whenever the consent copy below changes.
 */
const CONSENT_VERSION = '2026-07-09.v1';

/**
 * Onboarding profile and consent (L2-003, L2-027), ported from the
 * `onboarding-profile-consent` mock. Collects display name, personal
 * notification email, and IANA timezone (pre-filled from the browser, L2-003 c3),
 * plus the express, purpose-limited consent required before any profile data is
 * stored. On success the profile is complete and the user lands on their groups.
 */
@Component({
  selector: 'app-profile',
  imports: [
    ReactiveFormsModule,
    BannerComponent,
    IconComponent,
    OnboardingStepsComponent,
  ],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProfileComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AUTH_SERVICE);
  private readonly authState = inject(AuthStateService);
  private readonly router = inject(Router);

  protected readonly timezones = this.buildTimezones();

  protected readonly form = this.fb.nonNullable.group({
    displayName: ['', [Validators.required, Validators.maxLength(80)]],
    timezone: [this.timezones[0], [Validators.required]],
    notificationEmail: ['', [Validators.required, Validators.email]],
    consent: [false, [Validators.requiredTrue]],
    reminderFifteenMinutes: [true],
  });

  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);

  protected get displayName() {
    return this.form.controls.displayName;
  }

  protected get notificationEmail() {
    return this.form.controls.notificationEmail;
  }

  protected get consent() {
    return this.form.controls.consent;
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.submitting.set(true);
    this.error.set(null);

    // The T-15m reminder toggle is a notification preference persisted via a
    // separate endpoint (contract #25), wired in Week 3; it is not sent here.
    this.auth
      .completeProfile({
        displayName: value.displayName.trim(),
        notificationEmail: value.notificationEmail.trim(),
        timezone: value.timezone,
        consentAccepted: value.consent,
        consentVersion: CONSENT_VERSION,
      })
      .subscribe({
        next: (result) => {
          // Re-issued token carries profile_complete=true (L2-003 c1).
          this.authState.applyAuthResult(result);
          this.submitting.set(false);
          void this.router.navigate(['/groups']);
        },
        error: () => {
          this.submitting.set(false);
          this.error.set('We could not save your profile right now. Please try again.');
        },
      });
  }

  /** Detected browser IANA zone first (L2-003 c3), then common fallbacks, de-duplicated. */
  private buildTimezones(): string[] {
    let detected = '';
    try {
      detected = Intl.DateTimeFormat().resolvedOptions().timeZone ?? '';
    } catch {
      detected = '';
    }
    return [...new Set([detected, ...FALLBACK_TIMEZONES].filter(Boolean))];
  }
}
