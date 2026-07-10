import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners,
  provideZonelessChangeDetection,
} from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import {
  AUTH_SERVICE,
  AuthService,
  GROUPS_SERVICE,
  GroupsService,
  INVITATIONS_SERVICE,
  InvitationsService,
  authInterceptor,
} from '@narthex/api';
import { routes } from './app.routes';

/**
 * Root application configuration.
 *
 * - Zoneless change detection (no zone.js); the app is signals-first.
 * - Router with component input binding so route `data` (e.g. placeholder page
 *   titles) binds straight to component inputs.
 * - HttpClient with the functional auth interceptor (bearer header + 401 → sign-in).
 * - `AUTH_SERVICE` bound to the concrete HTTP `AuthService`; pages depend on the
 *   `IAuthService` contract, not the implementation.
 */
export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZonelessChangeDetection(),
    provideRouter(routes, withComponentInputBinding()),
    provideHttpClient(withInterceptors([authInterceptor])),
    { provide: AUTH_SERVICE, useExisting: AuthService },
    { provide: GROUPS_SERVICE, useExisting: GroupsService },
    { provide: INVITATIONS_SERVICE, useExisting: InvitationsService },
  ],
};
