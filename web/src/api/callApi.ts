/** The session has ended, so the user has to log in again. */
export class SessionExpiredError extends Error {}

/** Calls the API through the BFF. */
export async function callApi(path: string, options: RequestInit = {}): Promise<Response> {
  const headers = new Headers(options.headers)
  // The BFF rejects calls without this header, because other websites can't add it.
  headers.set('X-Csrf', '1')

  const response = await fetch(path, { ...options, headers })
  if (response.status === 401) {
    throw new SessionExpiredError()
  }

  return response
}
