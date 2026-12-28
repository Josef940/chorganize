import Container from '@mui/material/Container'
import Typography from '@mui/material/Typography'
import { useTranslation } from 'react-i18next'
import { getDisplayName, type User } from './useUser.ts'

interface HomePageProps {
  user: User
}

export function HomePage({ user }: HomePageProps) {
  const { t } = useTranslation()

  return (
    <Container maxWidth="sm" sx={{ paddingY: 6 }}>
      <Typography variant="h2" component="h1" sx={{ marginBottom: 1, overflowWrap: 'anywhere' }}>
        {t('homePage.welcome', { name: getDisplayName(user) })}
      </Typography>
      <Typography color="textSecondary">{t('homePage.noChoresYet')}</Typography>
    </Container>
  )
}
