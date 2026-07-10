/*
 * Public API surface of @narthex/domain — shared enums and the business DTOs
 * exchanged with the API (shapes follow the frozen contract, docs/api-contract.md).
 * One type per file.
 */

// Enums
export * from './lib/enums/group-role';
export * from './lib/enums/rsvp-response';
export * from './lib/enums/occurrence-status';
export * from './lib/enums/location-type';
export * from './lib/enums/membership-status';
export * from './lib/enums/recurrence-preset';

// Group / membership DTOs
export * from './lib/models/next-occurrence';
export * from './lib/models/group-summary';
export * from './lib/models/recent-cancellation';
export * from './lib/models/group-overview';
export * from './lib/models/group-created';
export * from './lib/models/member';
export * from './lib/models/invite-preview';

// Gathering / occurrence DTOs
export * from './lib/models/gathering';
export * from './lib/models/occurrence';
export * from './lib/models/occurrence-detail';
