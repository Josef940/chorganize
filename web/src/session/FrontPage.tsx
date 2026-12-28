import Alert from '@mui/material/Alert'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Container from '@mui/material/Container'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { useTranslation } from 'react-i18next'
import { ExampleChores } from './ExampleChores.tsx'
import { GoogleIcon } from './GoogleIcon.tsx'

export function FrontPage() {
  const { t } = useTranslation()
  // The BFF adds this to the address when the login was refused or interrupted.
  const hasLoginFailed = new URLSearchParams(window.location.search).has('loginFailed')

  return (
    <Container maxWidth="lg">
      <BackgroundGlow />
      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: { xs: '1fr', md: '1.1fr 1fr' },
          gap: { xs: 6, md: 10 },
          alignItems: 'center',
          paddingY: { xs: 5, md: 14 },
        }}
      >
        <Stack spacing={3} sx={{ alignItems: 'flex-start' }}>
          <Typography variant="h1">{t('frontPage.title')}</Typography>
          <Typography color="textSecondary" sx={{ fontSize: 19, lineHeight: 1.6, maxWidth: 460 }}>
            {t('frontPage.description')}
          </Typography>
          {hasLoginFailed && <Alert severity="error">{t('frontPage.loginFailed')}</Alert>}
          <Button
            variant="contained"
            size="large"
            href="/bff/login"
            startIcon={<GoogleIcon />}
            sx={{ minHeight: 54, paddingLeft: 1.75, fontSize: 16 }}
          >
            {t('frontPage.continueWithGoogle')}
          </Button>
        </Stack>
        <ExampleChores />
      </Box>
    </Container>
  )
}

function BackgroundGlow() {
  return (
    <Box
      sx={(theme) => ({
        position: 'fixed',
        inset: 0,
        zIndex: -1,
        background: `radial-gradient(60rem 40rem at 85% 10%, color-mix(in srgb, ${theme.vars?.palette.primary.main} 14%, transparent), transparent)`,
      })}
    />
  )
}
