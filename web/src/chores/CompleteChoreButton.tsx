import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import Typography from '@mui/material/Typography'
import { useTranslation } from 'react-i18next'
import { getToday } from './dates.ts'
import type { Chore } from './useChores.ts'
import { useCompleteChore } from './useCompleteChore.ts'

interface CompleteChoreButtonProps {
  chore: Chore
}

export function CompleteChoreButton({ chore }: CompleteChoreButtonProps) {
  const { t } = useTranslation()
  const { mutate: completeChore, isPending, isError } = useCompleteChore()

  if (chore.lastCompletedOn === getToday()) {
    return (
      <Typography role="status" variant="body2" color="textSecondary" sx={{ fontWeight: 600 }}>
        {t('chores.doneToday')}
      </Typography>
    )
  }

  return (
    <>
      <Button
        variant="contained"
        loading={isPending}
        aria-label={t('chores.markAsDone', { name: chore.name })}
        onClick={() => completeChore(chore.id)}
      >
        {t('chores.done')}
      </Button>
      {isError && (
        <Alert severity="error" sx={{ width: '100%' }}>
          {t('chores.markAsDoneFailed')}
        </Alert>
      )}
    </>
  )
}
