import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import CircularProgress from '@mui/material/CircularProgress'
import Stack from '@mui/material/Stack'
import { useTranslation } from 'react-i18next'
import { TopBar } from './layout/TopBar.tsx'
import { FrontPage } from './session/FrontPage.tsx'
import { HomePage } from './session/HomePage.tsx'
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
  const { t } = useTranslation()
  const { data: user, isPending, isFetching, refetch } = useUser()

  if (isPending) {
    return (
      <Stack sx={{ alignItems: 'center', paddingY: 12 }}>
        <CircularProgress aria-label={t('loading')} />
      </Stack>
    )
  }

  if (user === undefined) {
    return (
      <Stack spacing={3} sx={{ alignItems: 'center', paddingX: 2, paddingY: 12 }}>
        <Alert severity="error">{t('error.message')}</Alert>
        <Button variant="contained" loading={isFetching} onClick={() => refetch()}>
          {t('error.tryAgain')}
        </Button>
      </Stack>
    )
  }

  if (user === null) {
    return <FrontPage />
  }

  return <HomePage user={user} />
}
