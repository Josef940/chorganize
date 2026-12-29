import Button from '@mui/material/Button'
import Snackbar from '@mui/material/Snackbar'
import { useTranslation } from 'react-i18next'
import { getDaysUntil } from './dates.ts'
import type { Completion } from './useUndoCompletion.ts'

const visibleMilliseconds = 8000

export type Message =
  | { type: 'completed'; name: string; dueOn: string; completion: Completion }
  | { type: 'added'; name: string }
  | { type: 'undoFailed' }

interface ChoreMessageProps {
  message: Message
  isOpen: boolean
  isUndoing: boolean
  onUndo: (completion: Completion) => void
  onClose: () => void
}

/** Tells the user what happened to a chore, because it often moves to another page. */
export function ChoreMessage({ message, isOpen, isUndoing, onUndo, onClose }: ChoreMessageProps) {
  const { t } = useTranslation()

  function getText() {
    switch (message.type) {
      case 'completed':
        return t('messages.completed', { name: message.name, count: getDaysUntil(message.dueOn) })
      case 'added':
        return t('messages.added', { name: message.name })
      case 'undoFailed':
        return t('messages.undoFailed')
    }
  }

  return (
    <Snackbar
      open={isOpen}
      autoHideDuration={visibleMilliseconds}
      message={getText()}
      action={
        message.type === 'completed' && (
          <Button color="inherit" loading={isUndoing} onClick={() => onUndo(message.completion)}>
            {t('messages.undo')}
          </Button>
        )
      }
      onClose={(_, reason) => {
        // Otherwise the message would disappear as soon as the user clicks anywhere.
        if (reason !== 'clickaway') {
          onClose()
        }
      }}
    />
  )
}
