import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import { useTranslation } from 'react-i18next'

interface ErrorMessageProps {
  isRetrying: boolean
  onRetry: () => void
}

export function ErrorMessage({ isRetrying, onRetry }: ErrorMessageProps) {
  const { t } = useTranslation()

  return (
    <Stack spacing={3} sx={{ alignItems: 'center', paddingX: 2, paddingY: 12 }}>
      <Alert severity="error">{t('error.message')}</Alert>
      <Button variant="contained" loading={isRetrying} onClick={onRetry}>
        {t('error.tryAgain')}
      </Button>
    </Stack>
  )
}
