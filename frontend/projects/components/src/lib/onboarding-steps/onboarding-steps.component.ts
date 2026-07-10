import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { IconComponent } from '../icon/icon.component';

interface Step {
  readonly number: number;
  readonly label: string;
  readonly state: 'done' | 'current' | 'upcoming';
}

/**
 * Three-step onboarding progress indicator, ported from the mock `onboardingSteps`
 * helper. Completed steps show a check; the active step is marked `aria-current`.
 */
@Component({
  selector: 'nrx-onboarding-steps',
  imports: [IconComponent],
  templateUrl: './onboarding-steps.component.html',
  styleUrl: './onboarding-steps.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OnboardingStepsComponent {
  /** 1-based index of the current step. */
  readonly current = input.required<number>();

  private readonly labels = ['Personal account', 'Workplace', 'Your details'];

  protected readonly steps = computed<Step[]>(() =>
    this.labels.map((label, index) => {
      const number = index + 1;
      const current = this.current();
      return {
        number,
        label,
        state: number < current ? 'done' : number === current ? 'current' : 'upcoming',
      };
    }),
  );
}
