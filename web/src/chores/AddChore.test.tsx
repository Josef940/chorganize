import { fireEvent, screen, waitFor, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, beforeEach, expect, test, vi } from 'vitest'
import { renderApp } from '../testing/renderApp.tsx'
import { getHeader, stubBff } from '../testing/stubBff.ts'
import type { Chore } from './useChores.ts'

const plants: Chore = {
  id: 'plants-id',
  name: 'Water the plants',
  intervalCount: 5,
  intervalUnit: 'Days',
  lastCompletedOn: '2026-12-27',
  dueOn: '2027-01-01',
}

beforeEach(() => {
  vi.useFakeTimers({ toFake: ['Date'], now: new Date(2026, 11, 28, 0, 30) })
})

afterEach(() => {
  vi.useRealTimers()
})

async function openForm() {
  await userEvent.click(await screen.findByRole('button', { name: 'Add chore' }))
  return within(await screen.findByRole('dialog', { name: 'Add a chore' }))
}

function findCreation(fetchStub: ReturnType<typeof stubBff>) {
  return fetchStub.mock.calls.find(([path, options]) => path === '/api/chores' && options?.method === 'POST')
}

test('adds a chore, closes the form and shows the chore in the list', async () => {
  const fetchStub = stubBff({
    chores: [() => Response.json([]), () => Response.json([plants])],
    creation: () => Response.json(plants, { status: 201 }),
  })
  renderApp()

  const form = await openForm()
  await userEvent.type(form.getByLabelText('Name'), ' Water the plants ')
  await userEvent.clear(form.getByLabelText('Repeat every'))
  await userEvent.type(form.getByLabelText('Repeat every'), '5')
  await userEvent.click(form.getByRole('combobox', { name: 'Unit' }))
  await userEvent.click(screen.getByRole('option', { name: 'days' }))
  fireEvent.change(form.getByLabelText('Last done (optional)'), { target: { value: '2026-12-27' } })
  await userEvent.click(form.getByRole('button', { name: 'Add' }))

  await waitFor(() => expect(screen.queryByRole('dialog')).not.toBeInTheDocument())
  expect(screen.getByText('Water the plants')).toBeInTheDocument()
  expect(screen.getByRole('alert')).toHaveTextContent('Water the plants was added.')

  const options = findCreation(fetchStub)?.[1]
  expect(JSON.parse(String(options?.body))).toEqual({
    name: 'Water the plants',
    intervalCount: 5,
    intervalUnit: 'Days',
    lastCompletedOn: '2026-12-27',
  })
  expect(getHeader(options, 'X-Csrf')).toBe('1')
})

test('a chore can be added with only a name', async () => {
  const fetchStub = stubBff({ chores: [() => Response.json([])], creation: () => new Response(null, { status: 201 }) })
  renderApp()

  const form = await openForm()
  await userEvent.type(form.getByLabelText('Name'), 'Clean the oven{Enter}')

  await waitFor(() => expect(screen.queryByRole('dialog')).not.toBeInTheDocument())
  expect(JSON.parse(String(findCreation(fetchStub)?.[1]?.body))).toEqual({
    name: 'Clean the oven',
    intervalCount: 1,
    intervalUnit: 'Weeks',
    lastCompletedOn: null,
  })
})

test.each([
  { field: 'Name', value: '   ', expectedError: 'Write what needs to be done.' },
  { field: 'Repeat every', value: '', expectedError: 'Choose a whole number from 1 to 365.' },
  { field: 'Repeat every', value: '0', expectedError: 'Choose a whole number from 1 to 365.' },
  { field: 'Repeat every', value: '1.5', expectedError: 'Choose a whole number from 1 to 365.' },
  { field: 'Repeat every', value: '366', expectedError: 'Choose a whole number from 1 to 365.' },
  {
    field: 'Last done (optional)',
    value: '2026-12-29',
    expectedError: "Choose a full date that isn't in the future.",
  },
])('"$value" is not accepted as "$field"', async ({ field, value, expectedError }) => {
  const fetchStub = stubBff({ chores: [() => Response.json([])] })
  renderApp()

  const form = await openForm()
  fireEvent.change(form.getByLabelText('Name'), { target: { value: 'Clean the oven' } })
  fireEvent.change(form.getByLabelText(field), { target: { value } })
  await userEvent.click(form.getByRole('button', { name: 'Add' }))

  expect(form.getByLabelText(field)).toBeInvalid()
  expect(form.getByLabelText(field)).toHaveAccessibleDescription(expectedError)
  expect(findCreation(fetchStub)).toBeUndefined()
})

test('keeps the form and what the user wrote when saving fails', async () => {
  stubBff({ chores: [() => Response.json([])], creation: () => new Response(null, { status: 500 }) })
  renderApp()

  const form = await openForm()
  await userEvent.type(form.getByLabelText('Name'), 'Clean the oven')
  await userEvent.click(form.getByRole('button', { name: 'Add' }))

  expect(await form.findByRole('alert')).toHaveTextContent('The chore was not added. Please try again.')
  expect(form.getByLabelText('Name')).toHaveValue('Clean the oven')
})

test('explains that the user has too many chores', async () => {
  stubBff({ chores: [() => Response.json([])], creation: () => new Response(null, { status: 409 }) })
  renderApp()

  const form = await openForm()
  await userEvent.type(form.getByLabelText('Name'), 'Clean the oven')
  await userEvent.click(form.getByRole('button', { name: 'Add' }))

  expect(await form.findByRole('alert')).toHaveTextContent("You can't have more than 200 chores.")
})

test('the form is empty again after it was cancelled', async () => {
  stubBff({ chores: [() => Response.json([])] })
  renderApp()

  const form = await openForm()
  await userEvent.type(form.getByLabelText('Name'), 'Clean the oven')
  await userEvent.click(form.getByRole('button', { name: 'Cancel' }))
  await waitFor(() => expect(screen.queryByRole('dialog')).not.toBeInTheDocument())

  const reopenedForm = await openForm()
  expect(reopenedForm.getByLabelText('Name')).toHaveValue('')
})
