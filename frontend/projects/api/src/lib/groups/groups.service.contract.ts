import { InjectionToken } from '@angular/core';
import { Observable } from 'rxjs';
import {
  GroupCreated,
  GroupOverview,
  GroupSummary,
  Member,
} from '@narthex/domain';
import { CreateGroupRequest } from './models/create-group-request';
import { UpdateGroupRequest } from './models/update-group-request';
import { InviteLink } from './models/invite-link';

/**
 * Contract for the groups API surface (frozen contract routes 8–12, 15, 18).
 * Components depend on this abstraction via {@link GROUPS_SERVICE} so tests can
 * substitute a fake. Member promote/remove (routes 16/17) are wired in Week 3.
 */
export interface IGroupsService {
  /** Joined groups only — GET /api/workspaces/me/groups (L2-007, D6). */
  getMyGroups(): Observable<GroupSummary[]>;

  /** Create a group, optionally with a first gathering — POST /api/groups (L2-007). */
  createGroup(request: CreateGroupRequest): Observable<GroupCreated>;

  /** Group overview — GET /api/groups/{groupId} (L2-017). Non-members get a generic 404. */
  getOverview(groupId: string): Observable<GroupOverview>;

  /** Edit name/timezone — PUT /api/groups/{groupId} (steward, L2-007). */
  updateGroup(groupId: string, request: UpdateGroupRequest): Observable<GroupSummary>;

  /** Active members — GET /api/groups/{groupId}/members (member, L2-010). */
  getMembers(groupId: string): Observable<Member[]>;

  /** Rotate the invite link — POST /api/groups/{groupId}/invitations (steward, L2-008). */
  rotateInvite(groupId: string): Observable<InviteLink>;

  /** Leave the group — POST /api/groups/{groupId}/leave (member); 409 if last steward (L2-013). */
  leaveGroup(groupId: string): Observable<void>;
}

/** DI token for {@link IGroupsService}. */
export const GROUPS_SERVICE = new InjectionToken<IGroupsService>('GROUPS_SERVICE');
