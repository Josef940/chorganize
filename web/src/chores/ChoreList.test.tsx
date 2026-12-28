import { screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, beforeEach, expect, test, vi } from 'vitest'
import { renderApp } from '../testing/renderApp.tsx'
import { getHeader, stubBff } from '../testing/stubBff.ts'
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

  expect(await screen.findByText("You don't have any chores yet. Add the first one.")).toBeInTheDocument()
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

function createChores(count: number): Chore[] {
  return Array.from({ length: count }, (_, index) => ({
    ...bedsheets,
    id: `chore-${index + 1}`,
    name: `Chore ${index + 1}`,
  }))
}

function getChoreNames() {
  return screen.getAllByText(/^Chore \d+$/).map((name) => name.textContent)
}

test('shows 12 chores on each page', async () => {
  stubBff({ chores: [() => Response.json(createChores(25))] })
  renderApp()

  expect(await screen.findByText('Chore 1')).toBeInTheDocument()
  expect(getChoreNames()).toHaveLength(12)

  await userEvent.click(screen.getByRole('button', { name: 'Next page' }))
  expect(getChoreNames()[0]).toBe('Chore 13')
  expect(getChoreNames()).toHaveLength(12)
  expect(window.scrollTo).toHaveBeenCalledWith({ top: 0 })

  await userEvent.click(screen.getByRole('button', { name: 'Go to page 3' }))
  expect(getChoreNames()).toEqual(['Chore 25'])
  expect(screen.getByRole('button', { name: 'Next page' })).toBeDisabled()
})

test('shows no page numbers when all chores fit on one page', async () => {
  stubBff({ chores: [() => Response.json(createChores(12))] })
  renderApp()

  expect(await screen.findByText('Chore 12')).toBeInTheDocument()
  expect(screen.queryByRole('navigation', { name: 'Pages' })).not.toBeInTheDocument()
})

test('shows the last page when the page the user was on no longer exists', async () => {
  stubBff({
    chores: [() => Response.json(createChores(13)), () => Response.json(createChores(12))],
    completion: () => Response.json(bedsheets),
  })
  renderApp()
  await userEvent.click(await screen.findByRole('button', { name: 'Go to page 2' }))

  await userEvent.click(screen.getByRole('button', { name: 'Done: Chore 13' }))

  expect(await screen.findByText('Chore 1')).toBeInTheDocument()
  expect(getChoreNames()).toHaveLength(12)
})
