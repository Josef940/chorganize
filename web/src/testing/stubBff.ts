import { vi } from 'vitest'

export const loggedInUser = { name: 'Test User', email: 'test.user@example.com' }

interface BffResponses {
  /** Used in order, and the last one is repeated. */
  chores: (() => Response)[]
  creation?: () => Response
  completion?: () => Response
  undo?: () => Response
}

/** Answers calls like the BFF does for a user who is logged in. */
export function stubBff({ chores, creation, completion, undo }: BffResponses) {
  const choresResponses = [...chores]
  const notFound = () => new Response(null, { status: 404 })

  const fetchStub = vi.fn(async (path: string, options?: RequestInit) => {
    if (path === '/bff/user') {
      return Response.json(loggedInUser)
    }
    if (path === '/api/chores' && options?.method === 'POST') {
      return (creation ?? notFound)()
    }
    if (path === '/api/chores') {
      const createResponse = choresResponses.length > 1 ? choresResponses.shift() : choresResponses[0]
      return (createResponse ?? notFound)()
    }
    if (options?.method === 'DELETE') {
      return (undo ?? notFound)()
    }
    return (completion ?? notFound)()
  })

  vi.stubGlobal('fetch', fetchStub)
  return fetchStub
}

export function getHeader(options: RequestInit | undefined, name: string) {
  return new Headers(options?.headers).get(name)
}
