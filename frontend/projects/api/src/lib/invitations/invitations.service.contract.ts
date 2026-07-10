import { InjectionToken } from '@angular/core';
import { Observable } from 'rxjs';
import { InvitePreview } from '@narthex/domain';
import { JoinedGroup } from './models/joined-group';

/**
 * Contract for the invitations API surface (frozen contract routes 13–14).
 * Components depend on this via {@link INVITATIONS_SERVICE}.
 */
export interface IInvitationsService {
  /**
   * Minimal, non-leaky preview — GET /api/invitations/{token} (anon, L2-009 c1).
   * Invalid/rotated/expired/cross-tenant tokens return a generic 404 (L2-008 c3).
   */
  getPreview(token: string): Observable<InvitePreview>;

  /**
   * Accept the invite — POST /api/invitations/{token}/accept (verified, L2-009 c2).
   * Idempotent for existing active members.
   */
  accept(token: string): Observable<JoinedGroup>;
}

/** DI token for {@link IInvitationsService}. */
export const INVITATIONS_SERVICE = new InjectionToken<IInvitationsService>(
  'INVITATIONS_SERVICE',
);
