import Chip from '@mui/material/Chip'
import { useTranslation } from 'react-i18next'

interface DueChipProps {
  /** Negative when the chore is overdue, or null if it has never been completed. */
  daysUntilDue: number | null
}

export function DueChip({ daysUntilDue }: DueChipProps) {
  const { t } = useTranslation()

  if (daysUntilDue === null) {
    return <Chip label={t('chores.neverCompleted')} color="primary" variant="outlined" sx={{ fontWeight: 600 }} />
  }

  if (daysUntilDue < 0) {
    return <Chip label={t('chores.overdue', { count: -daysUntilDue })} color="secondary" sx={{ fontWeight: 600 }} />
  }

  if (daysUntilDue === 0) {
    return <Chip label={t('chores.dueToday')} color="primary" variant="outlined" sx={{ fontWeight: 600 }} />
  }

  return <Chip label={t('chores.dueIn', { count: daysUntilDue })} variant="outlined" sx={{ fontWeight: 600 }} />
}
