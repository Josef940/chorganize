import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { useTranslation } from 'react-i18next'
import { getToday } from './dates.ts'
import type { Chore } from './useChores.ts'
import { useCompleteChore } from './useCompleteChore.ts'
import type { Completion } from './useUndoCompletion.ts'

interface CompleteChoreButtonProps {
  chore: Chore
  isUndoing: boolean
  onCompleted: (completedChore: Chore) => void
  onUndo: (completion: Completion) => void
}

export function CompleteChoreButton({ chore, isUndoing, onCompleted, onUndo }: CompleteChoreButtonProps) {
  const { t } = useTranslation()
  const { mutate: completeChore, isPending, isError } = useCompleteChore(onCompleted)
  const today = getToday()

  if (chore.lastCompletedOn === today) {
    return (
      <Stack direction="row" spacing={0.5} sx={{ alignItems: 'center' }}>
        <Typography role="status" variant="body2" color="textSecondary" sx={{ fontWeight: 600 }}>
          {t('chores.doneToday')}
        </Typography>
        <Button
          disabled={isUndoing}
          aria-label={t('chores.undoChore', { name: chore.name })}
          onClick={() => onUndo({ choreId: chore.id, completedOn: today })}
          sx={{ paddingX: 1.5 }}
        >
          {t('messages.undo')}
        </Button>
      </Stack>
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
