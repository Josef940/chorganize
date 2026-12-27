import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { expect, test, vi } from 'vitest'
import { App } from './App.tsx'

const loggedInUser = { name: 'Test User', email: 'test.user@example.com' }

function renderApp() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  render(
    <QueryClientProvider client={queryClient}>
      <App />
    </QueryClientProvider>,
  )
}

test('shows a loading indicator while the user is loading', () => {
  vi.stubGlobal('fetch', vi.fn(() => new Promise(() => {})))

  renderApp()

  expect(screen.getByRole('progressbar', { name: 'Loading' })).toBeInTheDocument()
})

test('shows the Google login when nobody is logged in', async () => {
  vi.stubGlobal('fetch', vi.fn(async () => new Response(null, { status: 401 })))

  renderApp()

  const loginLink = await screen.findByRole('link', { name: 'Continue with Google' })
  expect(loginLink).toHaveAttribute('href', '/bff/login')
  expect(screen.queryByRole('button', { name: 'Log out' })).not.toBeInTheDocument()
})

test('shows the name and a logout button when the user is logged in', async () => {
  vi.stubGlobal('fetch', vi.fn(async () => Response.json(loggedInUser)))

  renderApp()

  expect(await screen.findByText('Logged in as Test User')).toBeInTheDocument()
  const logoutForm = screen.getByRole('button', { name: 'Log out' }).closest('form')
  expect(logoutForm).toHaveAttribute('action', '/bff/logout')
  expect(logoutForm).toHaveAttribute('method', 'post')
  expect(screen.queryByRole('link', { name: 'Continue with Google' })).not.toBeInTheDocument()
})

test('shows an error and lets the user try again', async () => {
  const fetchUser = vi
    .fn()
    .mockResolvedValueOnce(new Response(null, { status: 500 }))
    .mockResolvedValueOnce(Response.json(loggedInUser))
  vi.stubGlobal('fetch', fetchUser)

  renderApp()

  expect(await screen.findByRole('alert')).toHaveTextContent('Something went wrong. Please try again.')
  await userEvent.click(screen.getByRole('button', { name: 'Try again' }))
  expect(await screen.findByText('Logged in as Test User')).toBeInTheDocument()
})
