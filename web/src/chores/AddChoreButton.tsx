import AddRounded from '@mui/icons-material/AddRounded'
import Button from '@mui/material/Button'
import Dialog from '@mui/material/Dialog'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { AddChoreForm } from './AddChoreForm.tsx'
import { useCreateChore, type NewChore } from './useCreateChore.ts'

const titleId = 'add-chore-title'

export function AddChoreButton() {
  const { t } = useTranslation()
  const [isOpen, setIsOpen] = useState(false)
  const { mutate: createChore, isPending, isError, reset } = useCreateChore()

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
        <AddChoreForm titleId={titleId} isSaving={isPending} hasFailed={isError} onSave={save} onCancel={close} />
      </Dialog>
    </>
  )
}
