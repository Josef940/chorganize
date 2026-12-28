import { MutationCache, QueryCache, QueryClient } from '@tanstack/react-query'
import { SessionExpiredError } from './callApi.ts'

const maxRetries = 3

export function createQueryClient(): QueryClient {
  function handleError(error: Error) {
    if (error instanceof SessionExpiredError) {
      // Without a user, the app shows the front page.
      queryClient.setQueryData(['user'], null)
    }
  }

  const queryClient = new QueryClient({
    queryCache: new QueryCache({ onError: handleError }),
    mutationCache: new MutationCache({ onError: handleError }),
    defaultOptions: {
      queries: {
        retry: (failureCount, error) => !(error instanceof SessionExpiredError) && failureCount < maxRetries,
      },
    },
  })

  return queryClient
}
