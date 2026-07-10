import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { AuthStateService } from '@narthex/api';
import { IconComponent } from '@narthex/components';

/**
 * App topbar, ported from the mock `topbar()` helper: a workspace/group
 * breadcrumb on the left and, on the right, the "Private from your employer"
 * reassurance pill plus a sign-out action. The pill reinforces L2-026 — there is
 * no employer-facing surface.
 */
@Component({
  selector: 'app-topbar',
  imports: [IconComponent],
  templateUrl: './topbar.component.html',
  styleUrl: './topbar.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TopbarComponent {
  private readonly authState = inject(AuthStateService);
  private readonly router = inject(Router);

  readonly workspaceName = input('Northwind Aerospace');
  readonly groupName = input('Morning Prayer');

  protected signOut(): void {
    this.authState.clear();
    void this.router.navigate(['/sign-in']);
  }
}
