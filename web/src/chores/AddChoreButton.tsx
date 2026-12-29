import AddRounded from '@mui/icons-material/AddRounded'
import Button from '@mui/material/Button'
import Dialog from '@mui/material/Dialog'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { AddChoreForm } from './AddChoreForm.tsx'
import { useCreateChore, type NewChore } from './useCreateChore.ts'

const titleId = 'add-chore-title'

interface AddChoreButtonProps {
  onAdded: (name: string) => void
}

export function AddChoreButton({ onAdded }: AddChoreButtonProps) {
  const { t } = useTranslation()
  const [isOpen, setIsOpen] = useState(false)
  const { mutate: createChore, isPending, error, reset } = useCreateChore(onAdded)

  function open() {
    // Removes the error from an earlier attempt.
    reset()
    setIsOpen(true)
  }

  function close() {
    // Otherwise the user wouldn't see if saving failed.
    if (!isPending) {
      setIsOpen(false)
    }
  }

  function save(newChore: NewChore) {
    createChore(newChore, { onSuccess: () => setIsOpen(false) })
  }

  return (
    <>
      <Button variant="contained" startIcon={<AddRounded />} onClick={open}>
        {t('addChore.open')}
      </Button>
      <Dialog open={isOpen} onClose={close} fullWidth maxWidth="xs" aria-labelledby={titleId}>
        <AddChoreForm titleId={titleId} isSaving={isPending} error={error} onSave={save} onCancel={close} />
      </Dialog>
    </>
  )
}
