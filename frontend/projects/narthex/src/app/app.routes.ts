import { Routes } from '@angular/router';
import { authGuard, onboardingGuard, workspaceVerifiedGuard } from '@narthex/api';
import { currentGroupResolver } from './features/groups/current-group.resolver';

/**
 * Full application route map (plan "Routes"). Auth and onboarding screens render
 * under the two-column auth layout; the authenticated product renders under the
 * app shell behind the auth / workspace-verified / onboarding guards. Every page
 * is lazy-loaded so non-landing routes stay out of the initial bundle (L2-040 c2).
 *
 * Feature routes beyond auth are wired to a shared placeholder for Week 1 and are
 * replaced with real screens in later weeks.
 */
export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'sign-in' },

  // --- Auth + onboarding (auth layout) --------------------------------------
  {
    path: '',
    loadComponent: () =>
      import('./layout/auth-layout/auth-layout.component').then(
        (m) => m.AuthLayoutComponent,
      ),
    children: [
      {
        path: 'sign-in',
        title: 'Sign in — Narthex',
        loadComponent: () =>
          import('./features/auth/sign-in/sign-in.component').then(
            (m) => m.SignInComponent,
          ),
      },
      {
        path: 'sign-in/code',
        title: 'Enter your sign-in code — Narthex',
        loadComponent: () =>
          import('./features/auth/sign-in-code/sign-in-code.component').then(
            (m) => m.SignInCodeComponent,
          ),
      },
      {
        path: 'onboarding/work-email',
        title: 'Verify your workplace — Narthex',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/onboarding/work-email/work-email.component').then(
            (m) => m.WorkEmailComponent,
          ),
      },
      {
        path: 'onboarding/work-code',
        title: 'Confirm your workplace — Narthex',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/onboarding/work-code/work-code.component').then(
            (m) => m.WorkCodeComponent,
          ),
      },
      {
        path: 'onboarding/profile',
        title: 'Finish your profile — Narthex',
        canActivate: [authGuard, workspaceVerifiedGuard],
        loadComponent: () =>
          import('./features/onboarding/profile/profile.component').then(
            (m) => m.ProfileComponent,
          ),
      },
      {
        path: 'invite/:token',
        title: 'Private group invitation — Narthex',
        loadComponent: () =>
          import('./features/invite/invite.component').then((m) => m.InviteComponent),
      },
      {
        path: 'not-found',
        title: 'Not found — Narthex',
        loadComponent: () =>
          import('./features/shared/placeholder-page/placeholder-page.component').then(
            (m) => m.PlaceholderPageComponent,
          ),
        data: {
          eyebrow: 'Narthex',
          heading: 'This page is unavailable',
          description:
            'The link may be invalid or the resource may not be available to you.',
          icon: 'info',
        },
      },
    ],
  },

  // --- Authenticated product (app shell) ------------------------------------
  {
    path: '',
    loadComponent: () =>
      import('./layout/app-layout/app-layout.component').then(
        (m) => m.AppLayoutComponent,
      ),
    canActivate: [authGuard, workspaceVerifiedGuard, onboardingGuard],
    children: [
      {
        path: 'groups',
        title: 'Your groups — Narthex',
        loadComponent: () =>
          import('./features/groups/groups.component').then((m) => m.GroupsComponent),
      },
      {
        path: 'groups/new',
        title: 'Create a group — Narthex',
        loadComponent: () =>
          import('./features/groups/create-group/create-group.component').then(
            (m) => m.CreateGroupComponent,
          ),
      },
      {
        path: 'groups/created',
        title: 'Group created — Narthex',
        loadComponent: () =>
          import('./features/groups/group-created/group-created.component').then(
            (m) => m.GroupCreatedComponent,
          ),
      },
      {
        path: 'groups/:id',
        title: 'Group overview — Narthex',
        resolve: { overview: currentGroupResolver },
        loadComponent: () =>
          import('./features/groups/group-overview/group-overview.component').then(
            (m) => m.GroupOverviewComponent,
          ),
      },
      {
        path: 'groups/:id/gatherings',
        title: 'Gatherings — Narthex',
        resolve: { overview: currentGroupResolver },
        loadComponent: () =>
          import('./features/shared/placeholder-page/placeholder-page.component').then(
            (m) => m.PlaceholderPageComponent,
          ),
        data: { heading: 'Gatherings', icon: 'calendar' },
      },
      {
        path: 'groups/:id/gatherings/new',
        title: 'New gathering — Narthex',
        resolve: { overview: currentGroupResolver },
        loadComponent: () =>
          import('./features/shared/placeholder-page/placeholder-page.component').then(
            (m) => m.PlaceholderPageComponent,
          ),
        data: { heading: 'Schedule a gathering', icon: 'calendar' },
      },
      {
        path: 'groups/:id/members',
        title: 'Members — Narthex',
        resolve: { overview: currentGroupResolver },
        loadComponent: () =>
          import('./features/groups/members/members.component').then(
            (m) => m.MembersComponent,
          ),
      },
      {
        path: 'groups/:id/settings',
        title: 'Group settings — Narthex',
        resolve: { overview: currentGroupResolver },
        loadComponent: () =>
          import('./features/groups/group-settings/group-settings.component').then(
            (m) => m.GroupSettingsComponent,
          ),
      },
      {
        path: 'occurrences/:id',
        title: 'Occurrence — Narthex',
        loadComponent: () =>
          import('./features/shared/placeholder-page/placeholder-page.component').then(
            (m) => m.PlaceholderPageComponent,
          ),
        data: { heading: 'Occurrence detail', icon: 'calendar' },
      },
      {
        path: 'settings/profile',
        title: 'Profile settings — Narthex',
        loadComponent: () =>
          import('./features/shared/placeholder-page/placeholder-page.component').then(
            (m) => m.PlaceholderPageComponent,
          ),
        data: { eyebrow: 'Your account', heading: 'Profile settings', icon: 'user' },
      },
      {
        path: 'settings/notifications',
        title: 'Notification settings — Narthex',
        loadComponent: () =>
          import('./features/shared/placeholder-page/placeholder-page.component').then(
            (m) => m.PlaceholderPageComponent,
          ),
        data: { eyebrow: 'Your account', heading: 'Notifications', icon: 'bell' },
      },
      {
        path: 'settings/privacy',
        title: 'Privacy settings — Narthex',
        loadComponent: () =>
          import('./features/shared/placeholder-page/placeholder-page.component').then(
            (m) => m.PlaceholderPageComponent,
          ),
        data: { eyebrow: 'Your account', heading: 'Privacy', icon: 'shield' },
      },
    ],
  },

  { path: '**', redirectTo: 'not-found' },
];
