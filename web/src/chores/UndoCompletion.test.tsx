import { screen, waitFor, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, beforeEach, expect, test, vi } from 'vitest'
import { renderApp } from '../testing/renderApp.tsx'
import { getHeader, stubBff } from '../testing/stubBff.ts'
import type { Chore } from './useChores.ts'

const overdueChore: Chore = {
  id: 'bedsheets-id',
  name: 'Change the bedsheets',
  intervalCount: 3,
  intervalUnit: 'Weeks',
  lastCompletedOn: '2026-12-05',
  dueOn: '2026-12-26',
}

const completedChore: Chore = { ...overdueChore, lastCompletedOn: '2026-12-28', dueOn: '2027-01-18' }

beforeEach(() => {
  vi.useFakeTimers({ toFake: ['Date'], now: new Date(2026, 11, 28, 0, 30) })
})

afterEach(() => {
  vi.useRealTimers()
})

function expectUndoCall(fetchStub: ReturnType<typeof stubBff>) {
  const undoCall = fetchStub.mock.calls.find(([, options]) => options?.method === 'DELETE')
  expect(undoCall?.[0]).toBe('/api/chores/bedsheets-id/completions/2026-12-28')
  expect(getHeader(undoCall?.[1], 'X-Csrf')).toBe('1')
}

test('a completed chore can be undone from the message', async () => {
  const fetchStub = stubBff({
    chores: [
      () => Response.json([overdueChore]),
      () => Response.json([completedChore]),
      () => Response.json([overdueChore]),
    ],
    completion: () => Response.json(completedChore),
    undo: () => new Response(null, { status: 204 }),
  })
  renderApp()
  await userEvent.click(await screen.findByRole('button', { name: 'Done: Change the bedsheets' }))

  const message = await screen.findByRole('alert')
  expect(message).toHaveTextContent('Change the bedsheets is done. Next time in 21 days.')
  await userEvent.click(within(message).getByRole('button', { name: 'Undo' }))

  expect(await screen.findByText('2 days overdue')).toBeInTheDocument()
  await waitFor(() => expect(screen.queryByRole('alert')).not.toBeInTheDocument())
  expectUndoCall(fetchStub)
})

test('the message is still shown when the chore moves to another page', async () => {
  const otherChores = Array.from({ length: 12 }, (_, index) => ({ ...overdueChore, id: `other-${index}`, name: 'Other' }))
  stubBff({
    chores: [
      () => Response.json([overdueChore, ...otherChores]),
      () => Response.json([...otherChores, completedChore]),
    ],
    completion: () => Response.json(completedChore),
  })
  renderApp()

  await userEvent.click(await screen.findByRole('button', { name: 'Done: Change the bedsheets' }))

  await waitFor(() => expect(screen.queryByText('Change the bedsheets')).not.toBeInTheDocument())
  expect(screen.getByRole('alert')).toHaveTextContent('Change the bedsheets is done. Next time in 21 days.')
})

test('a chore that was done today can be undone from the list', async () => {
  const fetchStub = stubBff({
    chores: [() => Response.json([completedChore]), () => Response.json([overdueChore])],
    undo: () => new Response(null, { status: 204 }),
  })
  renderApp()

  await userEvent.click(await screen.findByRole('button', { name: 'Undo: Change the bedsheets' }))

  expect(await screen.findByRole('button', { name: 'Done: Change the bedsheets' })).toBeInTheDocument()
  expectUndoCall(fetchStub)
})

test('shows an error when undoing fails', async () => {
  stubBff({
    chores: [() => Response.json([completedChore])],
    undo: () => new Response(null, { status: 500 }),
  })
  renderApp()

  await userEvent.click(await screen.findByRole('button', { name: 'Undo: Change the bedsheets' }))

  expect(await screen.findByRole('alert')).toHaveTextContent('The chore is still marked as done. Please try again.')
  expect(screen.getByText('Done today')).toBeInTheDocument()
})
