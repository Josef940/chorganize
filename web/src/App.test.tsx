import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { expect, test, vi } from 'vitest'
import { renderApp } from './testing/renderApp.tsx'
import { loggedInUser } from './testing/stubBff.ts'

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

test('explains that the login was not completed', async () => {
  window.history.replaceState(null, '', '/?loginFailed')
  vi.stubGlobal('fetch', vi.fn(async () => new Response(null, { status: 401 })))

  renderApp()

  expect(await screen.findByRole('alert')).toHaveTextContent('The login was not completed. Please try again.')
  expect(screen.getByRole('link', { name: 'Continue with Google' })).toBeInTheDocument()
})

test('shows the name and a logout button when the user is logged in', async () => {
  vi.stubGlobal('fetch', vi.fn(async (path) => Response.json(path === '/bff/user' ? loggedInUser : [])))

  renderApp()

  expect(await screen.findByText('Test User')).toBeInTheDocument()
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
    .mockResolvedValueOnce(Response.json([]))
  vi.stubGlobal('fetch', fetchUser)

  renderApp()

  expect(await screen.findByRole('alert')).toHaveTextContent('Something went wrong. Please try again.')
  await userEvent.click(screen.getByRole('button', { name: 'Try again' }))
  expect(await screen.findByText('Test User')).toBeInTheDocument()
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
