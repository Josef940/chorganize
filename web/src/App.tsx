import { ChoreList } from './chores/ChoreList.tsx'
import { ErrorMessage } from './layout/ErrorMessage.tsx'
import { LoadingIndicator } from './layout/LoadingIndicator.tsx'
import { TopBar } from './layout/TopBar.tsx'
import { FrontPage } from './session/FrontPage.tsx'
import { useUser } from './session/useUser.ts'

export function App() {
  const { data: user } = useUser()

  return (
    <>
      <TopBar user={user ?? null} />
      <main>
        <CurrentPage />
      </main>
    </>
  )
}

function CurrentPage() {
  const { data: user, isPending, isFetching, refetch } = useUser()

  if (isPending) {
    return <LoadingIndicator />
  }

  if (user === undefined) {
    return <ErrorMessage isRetrying={isFetching} onRetry={refetch} />
  }

  if (user === null) {
    return <FrontPage />
  }

  return <ChoreList />
}
