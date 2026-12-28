import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import DialogActions from '@mui/material/DialogActions'
import DialogContent from '@mui/material/DialogContent'
import DialogTitle from '@mui/material/DialogTitle'
import MenuItem from '@mui/material/MenuItem'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import { useRef, useState, type SubmitEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { getToday } from './dates.ts'
import type { IntervalUnit } from './useChores.ts'
import { ChoreLimitReachedError, type NewChore } from './useCreateChore.ts'

// The same limits as in the API.
const maxNameLength = 100
const maxIntervalCount = 365
const maxChoresPerUser = 200

const intervalUnits: IntervalUnit[] = ['Days', 'Weeks', 'Months']

interface AddChoreFormProps {
  titleId: string
  isSaving: boolean
  /** Why the chore could not be saved, or null if nothing went wrong. */
  error: Error | null
  onSave: (newChore: NewChore) => void
  onCancel: () => void
}

export function AddChoreForm({ titleId, isSaving, error, onSave, onCancel }: AddChoreFormProps) {
  const { t } = useTranslation()
  const [name, setName] = useState('')
  const [intervalCount, setIntervalCount] = useState('1')
  const [intervalUnit, setIntervalUnit] = useState<IntervalUnit>('Weeks')
  const [lastCompletedOn, setLastCompletedOn] = useState('')
  const [isDateIncomplete, setIsDateIncomplete] = useState(false)
  const [hasTriedToSave, setHasTriedToSave] = useState(false)
  const dateInput = useRef<HTMLInputElement>(null)

  const count = Number(intervalCount)
  const today = getToday()
  const isNameMissing = name.trim() === ''
  const isCountInvalid = !Number.isInteger(count) || count < 1 || count > maxIntervalCount
  const isDateInvalid = isDateIncomplete || lastCompletedOn > today

  function handleSubmit(event: SubmitEvent) {
    event.preventDefault()
    setHasTriedToSave(true)

    // The browser reports a half-typed date as empty, so without this it would be left out without a warning.
    const isIncomplete = dateInput.current?.validity.badInput ?? false
    setIsDateIncomplete(isIncomplete)

    if (isNameMissing || isCountInvalid || isIncomplete || lastCompletedOn > today) {
      return
    }

    onSave({
      name: name.trim(),
      intervalCount: count,
      intervalUnit,
      lastCompletedOn: lastCompletedOn === '' ? null : lastCompletedOn,
    })
  }

  return (
    <form noValidate onSubmit={handleSubmit}>
      <DialogTitle id={titleId}>{t('addChore.title')}</DialogTitle>
      <DialogContent>
        <Stack spacing={2.5} sx={{ paddingTop: 1 }}>
          <TextField
            autoFocus
            label={t('addChore.name')}
            value={name}
            onChange={(event) => setName(event.target.value)}
            error={hasTriedToSave && isNameMissing}
            helperText={hasTriedToSave && isNameMissing && t('addChore.nameMissing')}
            slotProps={{ htmlInput: { maxLength: maxNameLength } }}
          />
          <Stack direction="row" spacing={1.5}>
            <TextField
              type="number"
              label={t('addChore.intervalCount')}
              value={intervalCount}
              onChange={(event) => setIntervalCount(event.target.value)}
              error={hasTriedToSave && isCountInvalid}
              helperText={hasTriedToSave && isCountInvalid && t('addChore.intervalCountInvalid', { max: maxIntervalCount })}
              slotProps={{ htmlInput: { min: 1, max: maxIntervalCount } }}
              sx={{ flex: 1 }}
            />
            <TextField
              select
              label={t('addChore.intervalUnit')}
              value={intervalUnit}
              onChange={(event) => setIntervalUnit(event.target.value as IntervalUnit)}
              sx={{ flex: 1 }}
            >
              {intervalUnits.map((unit) => (
                <MenuItem key={unit} value={unit}>
                  {t(`addChore.unit${unit}`, { count })}
                </MenuItem>
              ))}
            </TextField>
          </Stack>
          <TextField
            type="date"
            label={t('addChore.lastCompletedOn')}
            value={lastCompletedOn}
            onChange={(event) => {
              setLastCompletedOn(event.target.value)
              setIsDateIncomplete(false)
            }}
            error={hasTriedToSave && isDateInvalid}
            helperText={
              hasTriedToSave && isDateInvalid ? t('addChore.lastCompletedOnInvalid') : t('addChore.lastCompletedOnHelp')
            }
            inputRef={dateInput}
            slotProps={{ htmlInput: { max: today }, inputLabel: { shrink: true } }}
          />
          {error && (
            <Alert severity="error">
              {error instanceof ChoreLimitReachedError
                ? t('addChore.limitReached', { max: maxChoresPerUser })
                : t('addChore.failed')}
            </Alert>
          )}
        </Stack>
      </DialogContent>
      <DialogActions sx={{ paddingX: 3, paddingBottom: 3 }}>
        <Button disabled={isSaving} onClick={onCancel}>
          {t('addChore.cancel')}
        </Button>
        <Button type="submit" variant="contained" loading={isSaving}>
          {t('addChore.save')}
        </Button>
      </DialogActions>
    </form>
  )
}
