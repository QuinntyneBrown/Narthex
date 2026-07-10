import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  GroupCreated,
  GroupOverview,
  GroupSummary,
  Member,
} from '@narthex/domain';
import { IGroupsService } from './groups.service.contract';
import { CreateGroupRequest } from './models/create-group-request';
import { UpdateGroupRequest } from './models/update-group-request';
import { InviteLink } from './models/invite-link';

/**
 * HTTP implementation of {@link IGroupsService}. Routes and shapes follow the
 * frozen API contract (docs/api-contract.md) exactly. The workspace is implicit
 * in the bearer token (L2-022); it never appears in a URL or body.
 */
@Injectable({ providedIn: 'root' })
export class GroupsService implements IGroupsService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api';

  getMyGroups(): Observable<GroupSummary[]> {
    return this.http.get<GroupSummary[]>(`${this.base}/workspaces/me/groups`);
  }

  createGroup(request: CreateGroupRequest): Observable<GroupCreated> {
    return this.http.post<GroupCreated>(`${this.base}/groups`, request);
  }

  getOverview(groupId: string): Observable<GroupOverview> {
    return this.http.get<GroupOverview>(`${this.base}/groups/${encodeURIComponent(groupId)}`);
  }

  updateGroup(groupId: string, request: UpdateGroupRequest): Observable<GroupSummary> {
    return this.http.put<GroupSummary>(
      `${this.base}/groups/${encodeURIComponent(groupId)}`,
      request,
    );
  }

  getMembers(groupId: string): Observable<Member[]> {
    return this.http.get<Member[]>(
      `${this.base}/groups/${encodeURIComponent(groupId)}/members`,
    );
  }

  rotateInvite(groupId: string): Observable<InviteLink> {
    return this.http.post<InviteLink>(
      `${this.base}/groups/${encodeURIComponent(groupId)}/invitations`,
      {},
    );
  }

  leaveGroup(groupId: string): Observable<void> {
    return this.http.post<void>(
      `${this.base}/groups/${encodeURIComponent(groupId)}/leave`,
      {},
    );
  }
}
