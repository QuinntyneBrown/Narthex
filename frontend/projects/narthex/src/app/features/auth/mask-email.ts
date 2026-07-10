/**
 * Masks the local part of an email for display on the code-entry screens
 * (e.g. `priya.b@example.com` → `p••••@example.com`), matching the mock copy.
 * The domain is preserved so the work-verification screen can still show which
 * workplace the code was sent to.
 */
export function maskEmail(email: string): string {
  const at = email.indexOf('@');
  if (at <= 0) {
    return email;
  }
  return `${email[0]}••••${email.slice(at)}`;
}
