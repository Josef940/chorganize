import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import CircularProgress from '@mui/material/CircularProgress'
import Container from '@mui/material/Container'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { HomePage } from './session/HomePage.tsx'
import { LoginPage } from './session/LoginPage.tsx'
import { useUser } from './session/useUser.ts'

export function App() {
  return (
    <Container component="main" maxWidth="sm">
      <Stack spacing={3} sx={{ alignItems: 'center', textAlign: 'center', paddingY: 8 }}>
        <Typography variant="h3" component="h1">
          Chorganize
        </Typography>
        <CurrentPage />
      </Stack>
    </Container>
  )
}

function CurrentPage() {
  const { data: user, isPending, isFetching, refetch } = useUser()

  if (isPending) {
    return <CircularProgress aria-label="Loading" />
  }

  if (user === undefined) {
    return (
      <>
        <Alert severity="error">Something went wrong. Please try again.</Alert>
        <Button variant="contained" loading={isFetching} onClick={() => refetch()}>
          Try again
        </Button>
      </>
    )
  }

  if (user === null) {
    return <LoginPage />
  }

  return <HomePage user={user} />
}
