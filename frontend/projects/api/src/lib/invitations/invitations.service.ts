import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { InvitePreview } from '@narthex/domain';
import { IInvitationsService } from './invitations.service.contract';
import { JoinedGroup } from './models/joined-group';

/**
 * HTTP implementation of {@link IInvitationsService}. Routes and shapes follow
 * the frozen API contract (docs/api-contract.md). The token is untrusted input
 * and is URL-encoded.
 */
@Injectable({ providedIn: 'root' })
export class InvitationsService implements IInvitationsService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api';

  getPreview(token: string): Observable<InvitePreview> {
    return this.http.get<InvitePreview>(
      `${this.base}/invitations/${encodeURIComponent(token)}`,
    );
  }

  accept(token: string): Observable<JoinedGroup> {
    return this.http.post<JoinedGroup>(
      `${this.base}/invitations/${encodeURIComponent(token)}/accept`,
      {},
    );
  }
}
