import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { GROUPS_SERVICE } from '@narthex/api';
import { GroupOverview } from '@narthex/domain';
import { catchError, of, tap } from 'rxjs';
import { CurrentGroupService } from '../../shell/current-group.service';

/**
 * Resolves the group overview for a `/groups/:id` route and publishes it to
 * {@link CurrentGroupService} so the sidebar reflects the real group name and the
 * caller's role. On failure (nonexistent, cross-workspace, or removed — all a
 * generic 404, L2-035) it clears the context and resolves null rather than
 * blocking navigation; the page then renders its unavailable state.
 */
export const currentGroupResolver: ResolveFn<GroupOverview | null> = (route) => {
  const groups = inject(GROUPS_SERVICE);
  const current = inject(CurrentGroupService);
  const groupId = route.paramMap.get('id') ?? '';

  return groups.getOverview(groupId).pipe(
    tap((overview) => current.set(overview)),
    catchError(() => {
      current.clear();
      return of(null);
    }),
  );
};
