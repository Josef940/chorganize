import { screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, beforeEach, expect, test, vi } from 'vitest'
import { loggedInUser, renderApp } from '../testing/renderApp.tsx'
import { i18n } from '../translations/i18n.ts'
import type { Chore } from './useChores.ts'

const bedsheets: Chore = {
  id: 'bedsheets-id',
  name: 'Change the bedsheets',
  intervalCount: 3,
  intervalUnit: 'Weeks',
  lastCompletedOn: '2026-12-05',
  dueOn: '2026-12-26',
}

beforeEach(() => {
  // Shortly after midnight, when it's still the day before in UTC for users in Denmark.
  vi.useFakeTimers({ toFake: ['Date'], now: new Date(2026, 11, 28, 0, 30) })
})

afterEach(() => {
  vi.useRealTimers()
})

/** Answers calls like the BFF. The responses are used in order, and the last one is repeated. */
function stubBff(responses: { chores: (() => Response)[]; completion?: () => Response }) {
  const choresResponses = [...responses.chores]
  const fetchStub = vi.fn(async (path: string, _options?: RequestInit) => {
    if (path === '/bff/user') {
      return Response.json(loggedInUser)
    }
    if (path === '/api/chores') {
      const createResponse = choresResponses.length > 1 ? choresResponses.shift() : choresResponses[0]
      return createResponse?.() ?? new Response(null, { status: 404 })
    }
    return responses.completion?.() ?? new Response(null, { status: 404 })
  })
  vi.stubGlobal('fetch', fetchStub)
  return fetchStub
}

function getHeader(options: RequestInit | undefined, name: string) {
  return new Headers(options?.headers).get(name)
}

test.each([
  { dueOn: '2026-12-26', expectedText: '2 days overdue' },
  { dueOn: '2026-12-27', expectedText: '1 day overdue' },
  { dueOn: '2026-12-28', expectedText: 'Today' },
  { dueOn: '2026-12-29', expectedText: 'Tomorrow' },
  { dueOn: '2027-01-09', expectedText: 'In 12 days' },
  { dueOn: null, expectedText: 'Not done yet' },
])('a chore that is due on $dueOn shows "$expectedText"', async ({ dueOn, expectedText }) => {
  stubBff({ chores: [() => Response.json([{ ...bedsheets, dueOn }])] })

  renderApp()

  const chore = within(await screen.findByRole('listitem'))
  expect(chore.getByText('Change the bedsheets')).toBeInTheDocument()
  expect(chore.getByText('Every 3 weeks')).toBeInTheDocument()
  expect(chore.getByText(expectedText)).toBeInTheDocument()
})

test('completing a chore saves the date where the user is, and updates the list', async () => {
  const completedChore = { ...bedsheets, lastCompletedOn: '2026-12-28', dueOn: '2027-01-18' }
  const fetchStub = stubBff({
    chores: [() => Response.json([bedsheets]), () => Response.json([completedChore])],
    completion: () => Response.json(completedChore),
  })
  renderApp()

  await userEvent.click(await screen.findByRole('button', { name: 'Done: Change the bedsheets' }))

  expect(await screen.findByText('Done today')).toBeInTheDocument()
  expect(screen.getByText('In 21 days')).toBeInTheDocument()
  expect(screen.queryByRole('button', { name: 'Done: Change the bedsheets' })).not.toBeInTheDocument()

  const completionCall = fetchStub.mock.calls.find(([path]) => path === '/api/chores/bedsheets-id/completions')
  const options = completionCall?.[1]
  expect(options?.method).toBe('POST')
  expect(options?.body).toBe('{"completedOn":"2026-12-28"}')
  expect(getHeader(options, 'X-Csrf')).toBe('1')
})

test('a chore that was already completed in another tab is shown as done', async () => {
  const completedChore = { ...bedsheets, lastCompletedOn: '2026-12-28', dueOn: '2027-01-18' }
  stubBff({
    chores: [() => Response.json([bedsheets]), () => Response.json([completedChore])],
    completion: () => new Response(null, { status: 409 }),
  })
  renderApp()

  await userEvent.click(await screen.findByRole('button', { name: 'Done: Change the bedsheets' }))

  expect(await screen.findByText('Done today')).toBeInTheDocument()
  expect(screen.queryByRole('alert')).not.toBeInTheDocument()
})

test('shows an error when a chore could not be completed, and keeps the chore as it was', async () => {
  stubBff({
    chores: [() => Response.json([bedsheets])],
    completion: () => new Response(null, { status: 500 }),
  })
  renderApp()

  await userEvent.click(await screen.findByRole('button', { name: 'Done: Change the bedsheets' }))

  expect(await screen.findByRole('alert')).toHaveTextContent('The chore was not marked as done. Please try again.')
  expect(screen.getByText('2 days overdue')).toBeInTheDocument()
  expect(screen.getByRole('button', { name: 'Done: Change the bedsheets' })).toBeEnabled()
})

test('tells the user when there are no chores', async () => {
  stubBff({ chores: [() => Response.json([])] })

  renderApp()

  expect(await screen.findByText("You don't have any chores yet.")).toBeInTheDocument()
})

test('shows an error when the chores could not be loaded, and lets the user try again', async () => {
  stubBff({ chores: [() => new Response(null, { status: 500 }), () => Response.json([bedsheets])] })
  renderApp()

  expect(await screen.findByRole('alert')).toHaveTextContent('Something went wrong. Please try again.')
  await userEvent.click(screen.getByRole('button', { name: 'Try again' }))

  expect(await screen.findByText('Change the bedsheets')).toBeInTheDocument()
})

test('shows the front page when the session expired before the chores were loaded', async () => {
  stubBff({ chores: [() => new Response(null, { status: 401 })] })

  renderApp()

  expect(await screen.findByRole('link', { name: 'Continue with Google' })).toBeInTheDocument()
})

test('shows the front page when the session expired before a chore was completed', async () => {
  stubBff({
    chores: [() => Response.json([bedsheets])],
    completion: () => new Response(null, { status: 401 }),
  })
  renderApp()

  await userEvent.click(await screen.findByRole('button', { name: 'Done: Change the bedsheets' }))

  expect(await screen.findByRole('link', { name: 'Continue with Google' })).toBeInTheDocument()
})

test('shows the chores in Danish', async () => {
  await i18n.changeLanguage('da')
  stubBff({ chores: [() => Response.json([bedsheets])] })

  renderApp()

  expect(await screen.findByText('Hver 3. uge')).toBeInTheDocument()
  expect(screen.getByText('2 dage over tid')).toBeInTheDocument()
  expect(screen.getByRole('button', { name: 'Færdig: Change the bedsheets' })).toBeInTheDocument()
})
