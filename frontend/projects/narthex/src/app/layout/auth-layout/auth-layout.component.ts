import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AuthStoryComponent } from '../auth-story/auth-story.component';

/**
 * Two-column layout for the sign-in and onboarding screens, ported from the
 * mock `authShell`. The narrative panel sits on the left; the routed page fills
 * the panel on the right. Carries the skip link and the `#main-content` target.
 */
@Component({
  selector: 'app-auth-layout',
  imports: [RouterOutlet, AuthStoryComponent],
  templateUrl: './auth-layout.component.html',
  styleUrl: './auth-layout.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AuthLayoutComponent {}
