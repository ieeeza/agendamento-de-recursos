export const APP_NAME = "Resource Scheduler";
export const APP_DESCRIPTION = "Resource and environment booking management";

// Empty means same-origin, which is the safe production default when the export is served by the API/IIS.
export const API_BASE_URL = (process.env.NEXT_PUBLIC_API_BASE_URL || "").replace(/\/$/, "");

export const ALLOWED_EMAIL_DOMAIN = (process.env.NEXT_PUBLIC_ALLOWED_EMAIL_DOMAIN || "")
  .trim()
  .replace(/^@/, "")
  .toLowerCase();

export const EMAIL_PLACEHOLDER = ALLOWED_EMAIL_DOMAIN ? `user@${ALLOWED_EMAIL_DOMAIN}` : "user@example.com";

export function isEmailAllowed(email: string): boolean {
  const normalizedEmail = email.trim().toLowerCase();

  if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(normalizedEmail)) {
    return false;
  }

  const domain = normalizedEmail.slice(normalizedEmail.lastIndexOf("@") + 1);
  return !ALLOWED_EMAIL_DOMAIN || domain === ALLOWED_EMAIL_DOMAIN;
}
