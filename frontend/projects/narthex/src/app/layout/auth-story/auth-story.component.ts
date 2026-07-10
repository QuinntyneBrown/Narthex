import { ChangeDetectionStrategy, Component } from '@angular/core';
import { BrandComponent, IconComponent } from '@narthex/components';

/**
 * The dark narrative panel shown on the left of every auth screen, ported from
 * the mock `authStory()` helper. Purely decorative context; the interactive
 * content lives in the panel on the right.
 */
@Component({
  selector: 'app-auth-story',
  imports: [BrandComponent, IconComponent],
  templateUrl: './auth-story.component.html',
  styleUrl: './auth-story.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AuthStoryComponent {}
