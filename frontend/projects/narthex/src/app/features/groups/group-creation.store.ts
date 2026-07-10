import { Injectable, signal } from '@angular/core';
import { GroupCreated } from '@narthex/domain';

/**
 * Carries the just-created group (including its one-time-visible invite URL) from
 * the create-group screen to the group-created screen. In-memory only; on a hard
 * reload the created screen finds it empty and redirects back to the groups list.
 */
@Injectable({ providedIn: 'root' })
export class GroupCreationStore {
  readonly lastCreated = signal<GroupCreated | null>(null);
}
