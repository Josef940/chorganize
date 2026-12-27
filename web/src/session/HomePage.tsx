import Button from '@mui/material/Button'
import Typography from '@mui/material/Typography'
import type { User } from './useUser.ts'

interface HomePageProps {
  user: User
}

export function HomePage({ user }: HomePageProps) {
  return (
    <>
      <Typography>Logged in as {user.name ?? user.email}</Typography>
      {/* A real form post, because the browser has to follow the redirect to Keycloak's logout. */}
      <form method="post" action="/bff/logout">
        <Button type="submit" variant="outlined">
          Log out
        </Button>
      </form>
    </>
  )
}
