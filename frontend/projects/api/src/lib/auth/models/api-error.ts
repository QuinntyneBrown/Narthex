/**
 * Standard error envelope for all non-2xx responses, per the frozen API contract
 * (docs/api-contract.md). Validation failures (400) additionally carry per-field
 * messages. The `message` is always safe to show; it never leaks resource
 * existence or internals (L2-035).
 */
export interface ApiError {
  readonly correlationId: string;
  readonly message: string;
  /** Present on 400 validation failures: field name → messages. */
  readonly errors?: Record<string, string[]>;
}
