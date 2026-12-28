import { ThemeProvider } from '@mui/material/styles'
import { QueryClientProvider } from '@tanstack/react-query'
import { render } from '@testing-library/react'
import { createQueryClient } from '../api/createQueryClient.ts'
import { App } from '../App.tsx'
import { theme } from '../theme.ts'

export const loggedInUser = { name: 'Test User', email: 'test.user@example.com' }

export function renderApp() {
  const queryClient = createQueryClient()
  // Retrying takes several seconds, so the tests see the error right away instead.
  queryClient.setDefaultOptions({ queries: { retry: false } })

  render(
    <QueryClientProvider client={queryClient}>
      <ThemeProvider theme={theme} noSsr>
        <App />
      </ThemeProvider>
    </QueryClientProvider>,
  )
}
