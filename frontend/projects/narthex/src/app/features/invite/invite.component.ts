import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { INVITATIONS_SERVICE } from '@narthex/api';
import { InvitePreview } from '@narthex/domain';
import { BannerComponent, IconComponent } from '@narthex/components';

/**
 * Invite preview + accept (L2-009), ported from the `invite-preview` mock and the
 * generic invite-error state. The preview shows at most the group name and
 * schedule (L2-009 c1). Invalid/rotated/expired/cross-tenant tokens resolve to a
 * single neutral "This invitation isn't available" state that never names a group
 * (L2-008 c3, L2-035). Accepting requires a signed-in, workspace-verified user:
 * a 401 is handled by the interceptor (→ sign-in, returning here); a 403 prompts
 * workspace verification (L2-009 c3).
 */
@Component({
  selector: 'app-invite',
  imports: [RouterLink, BannerComponent, IconComponent],
  templateUrl: './invite.component.html',
  styleUrl: './invite.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class InviteComponent {
  private readonly invitations = inject(INVITATIONS_SERVICE);
  private readonly router = inject(Router);
  private readonly token = inject(ActivatedRoute).snapshot.paramMap.get('token') ?? '';

  protected readonly loading = signal(true);
  protected readonly preview = signal<InvitePreview | null>(null);
  protected readonly unavailable = signal(false);
  protected readonly needsWorkspace = signal(false);
  protected readonly joining = signal(false);

  constructor() {
    this.invitations.getPreview(this.token).subscribe({
      next: (preview) => {
        this.preview.set(preview);
        this.loading.set(false);
      },
      error: () => {
        this.unavailable.set(true);
        this.loading.set(false);
      },
    });
  }

  protected join(): void {
    this.joining.set(true);
    this.invitations.accept(this.token).subscribe({
      next: ({ groupId }) => void this.router.navigate(['/groups', groupId]),
      error: (error: unknown) => {
        this.joining.set(false);
        if (error instanceof HttpErrorResponse && error.status === 403) {
          this.needsWorkspace.set(true);
        } else if (!(error instanceof HttpErrorResponse && error.status === 401)) {
          // A 401 is handled by the interceptor (redirect to sign-in, returning here).
          this.unavailable.set(true);
        }
      },
    });
  }
}
