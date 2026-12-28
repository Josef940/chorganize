import { ThemeProvider } from '@mui/material/styles'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { expect, test, vi } from 'vitest'
import { App } from './App.tsx'
import { theme } from './theme.ts'

const loggedInUser = { name: 'Test User', email: 'test.user@example.com' }

function renderApp() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  render(
    <QueryClientProvider client={queryClient}>
      <ThemeProvider theme={theme} noSsr>
        <App />
      </ThemeProvider>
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

  expect(await screen.findByText('Welcome, Test User')).toBeInTheDocument()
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
  expect(await screen.findByText('Welcome, Test User')).toBeInTheDocument()
})

test('switches between light and dark mode, and remembers the choice', async () => {
  vi.stubGlobal('fetch', vi.fn(async () => new Response(null, { status: 401 })))
  renderApp()

  await userEvent.click(screen.getByRole('button', { name: 'Switch to dark mode' }))

  expect(document.documentElement).toHaveAttribute('data-color-scheme', 'dark')
  expect(localStorage.getItem('mui-mode')).toBe('dark')

  await userEvent.click(screen.getByRole('button', { name: 'Switch to light mode' }))

  expect(document.documentElement).toHaveAttribute('data-color-scheme', 'light')
})

test('switches to Danish, and remembers the choice', async () => {
  vi.stubGlobal('fetch', vi.fn(async () => new Response(null, { status: 401 })))
  renderApp()

  await userEvent.click(screen.getByRole('button', { name: 'Choose language' }))
  await userEvent.click(screen.getByRole('menuitem', { name: 'Dansk' }))

  expect(await screen.findByRole('link', { name: 'Fortsæt med Google' })).toBeInTheDocument()
  expect(document.documentElement).toHaveAttribute('lang', 'da')
  expect(localStorage.getItem('chorganize-language')).toBe('da')
})
