import Avatar from '@mui/material/Avatar'
import Button from '@mui/material/Button'
import Typography from '@mui/material/Typography'
import { useTranslation } from 'react-i18next'
import { getDisplayName, type User } from '../session/useUser.ts'

interface UserSectionProps {
  user: User
}

export function UserSection({ user }: UserSectionProps) {
  const { t } = useTranslation()
  const displayName = getDisplayName(user)

  return (
    <>
      <Avatar
        aria-hidden
        sx={{
          display: { xs: 'none', sm: 'flex' },
          width: 36,
          height: 36,
          fontSize: 15,
          fontWeight: 600,
          bgcolor: 'primary.main',
          color: 'primary.contrastText',
        }}
      >
        {displayName.charAt(0).toUpperCase()}
      </Avatar>
      <Typography noWrap sx={{ display: { xs: 'none', sm: 'block' }, maxWidth: 200, paddingX: 1, fontWeight: 500 }}>
        {displayName}
      </Typography>
      {/* A real form post, because the browser has to follow the redirect to Keycloak's logout. */}
      <form method="post" action="/bff/logout">
        <Button type="submit" color="inherit" sx={{ paddingX: { xs: 1, sm: 2.5 }, whiteSpace: 'nowrap' }}>
          {t('topBar.logOut')}
        </Button>
      </form>
    </>
  )
}
