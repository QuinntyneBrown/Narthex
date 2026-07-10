/*
 * Public API surface of @narthex/api — the client-side data-access layer:
 * auth service + contract, signal-based session state, functional interceptor,
 * route guards, and the request/response models. Shapes follow the frozen API
 * contract (docs/api-contract.md). One type per file.
 */

// Auth models
export * from './lib/auth/models/request-code-request';
export * from './lib/auth/models/verify-code-request';
export * from './lib/auth/models/request-work-code-request';
export * from './lib/auth/models/verify-work-code-request';
export * from './lib/auth/models/complete-profile-request';
export * from './lib/auth/models/auth-result';
export * from './lib/auth/models/api-error';
export * from './lib/auth/models/auth-session';

// Auth services, contract, interceptor
export * from './lib/auth/auth.service.contract';
export * from './lib/auth/auth.service';
export * from './lib/auth/auth-state.service';
export * from './lib/auth/auth.interceptor';

// Guards
export * from './lib/guards/auth.guard';
export * from './lib/guards/onboarding.guard';
export * from './lib/guards/workspace-verified.guard';

// Groups
export * from './lib/groups/models/create-gathering-request';
export * from './lib/groups/models/create-group-request';
export * from './lib/groups/models/update-group-request';
export * from './lib/groups/models/invite-link';
export * from './lib/groups/groups.service.contract';
export * from './lib/groups/groups.service';

// Invitations
export * from './lib/invitations/models/joined-group';
export * from './lib/invitations/invitations.service.contract';
export * from './lib/invitations/invitations.service';
