import Container from '@mui/material/Container'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { ErrorMessage } from '../layout/ErrorMessage.tsx'
import { LoadingIndicator } from '../layout/LoadingIndicator.tsx'
import { AddChoreButton } from './AddChoreButton.tsx'
import { ChoreCard } from './ChoreCard.tsx'
import { ChoreMessage } from './ChoreMessage.tsx'
import { CompleteChoreButton } from './CompleteChoreButton.tsx'
import { getDaysUntil } from './dates.ts'
import { PageNavigation } from './PageNavigation.tsx'
import { useChoreMessage } from './useChoreMessage.ts'
import { useChores, type Chore } from './useChores.ts'
import { useUndoCompletion, type Completion } from './useUndoCompletion.ts'

const choresPerPage = 12

export function ChoreList() {
  const { t } = useTranslation()
  const { shownMessage, showMessage, closeMessage } = useChoreMessage()
  const { mutate: undoCompletion, isPending: isUndoing } = useUndoCompletion({
    onUndone: closeMessage,
    onFailed: () => showMessage({ type: 'undoFailed' }),
  })

  function showCompletedMessage({ id, name, lastCompletedOn, dueOn }: Chore) {
    if (lastCompletedOn !== null && dueOn !== null) {
      showMessage({ type: 'completed', name, dueOn, completion: { choreId: id, completedOn: lastCompletedOn } })
    }
  }

  return (
    <Container maxWidth="sm" sx={{ paddingY: { xs: 4, sm: 6 } }}>
      <Stack
        direction="row"
        sx={{ flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', gap: 1.5, marginBottom: 3 }}
      >
        <Typography variant="h2" component="h1">
          {t('chores.title')}
        </Typography>
        <AddChoreButton onAdded={(name) => showMessage({ type: 'added', name })} />
      </Stack>
      <Chores isUndoing={isUndoing} onCompleted={showCompletedMessage} onUndo={undoCompletion} />
      {shownMessage && (
        <ChoreMessage
          key={shownMessage.id}
          message={shownMessage.message}
          isOpen={shownMessage.isOpen}
          isUndoing={isUndoing}
          onUndo={undoCompletion}
          onClose={closeMessage}
        />
      )}
    </Container>
  )
}

interface ChoresProps {
  isUndoing: boolean
  onCompleted: (completedChore: Chore) => void
  onUndo: (completion: Completion) => void
}

function Chores({ isUndoing, onCompleted, onUndo }: ChoresProps) {
  const { t } = useTranslation()
  const { data: chores, isPending, isFetching, refetch } = useChores()
  const [chosenPage, setChosenPage] = useState(1)

  if (isPending) {
    return <LoadingIndicator />
  }

  if (chores === undefined) {
    return <ErrorMessage isRetrying={isFetching} onRetry={refetch} />
  }

  if (chores.length === 0) {
    return <Typography color="textSecondary">{t('chores.empty')}</Typography>
  }

  // There can be fewer pages than before after the list is loaded again, so the chosen page may no longer exist.
  const pageCount = Math.ceil(chores.length / choresPerPage)
  const page = Math.min(chosenPage, pageCount)
  const firstChore = (page - 1) * choresPerPage
  const choresOnPage = chores.slice(firstChore, firstChore + choresPerPage)

  function goToPage(newPage: number) {
    setChosenPage(newPage)
    window.scrollTo({ top: 0 })
  }

  return (
    <>
      <Stack component="ul" spacing={1.5} sx={{ listStyle: 'none', margin: 0, padding: 0 }}>
        {choresOnPage.map((chore) => (
          <ChoreCard
            key={chore.id}
            name={chore.name}
            intervalCount={chore.intervalCount}
            intervalUnit={chore.intervalUnit}
            daysUntilDue={chore.dueOn === null ? null : getDaysUntil(chore.dueOn)}
          >
            <CompleteChoreButton chore={chore} isUndoing={isUndoing} onCompleted={onCompleted} onUndo={onUndo} />
          </ChoreCard>
        ))}
      </Stack>
      {pageCount > 1 && <PageNavigation page={page} pageCount={pageCount} onPageChange={goToPage} />}
    </>
  )
}
