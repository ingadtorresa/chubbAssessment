/** Success message passed through router navigation state, e.g. "Quote created." after a redirect. */
export function readNavigationNotice(): string | null {
  const state = history.state as { notice?: unknown } | null;
  return typeof state?.notice === 'string' ? state.notice : null;
}
