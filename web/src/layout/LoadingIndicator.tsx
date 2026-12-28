import CircularProgress from '@mui/material/CircularProgress'
import Stack from '@mui/material/Stack'
import { useTranslation } from 'react-i18next'

export function LoadingIndicator() {
  const { t } = useTranslation()

  return (
    <Stack sx={{ alignItems: 'center', paddingY: 12 }}>
      <CircularProgress aria-label={t('loading')} />
    </Stack>
  )
}
