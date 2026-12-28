import Container from '@mui/material/Container'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { ErrorMessage } from '../layout/ErrorMessage.tsx'
import { LoadingIndicator } from '../layout/LoadingIndicator.tsx'
import { AddChoreButton } from './AddChoreButton.tsx'
import { ChoreCard } from './ChoreCard.tsx'
import { CompleteChoreButton } from './CompleteChoreButton.tsx'
import { getDaysUntil } from './dates.ts'
import { PageNavigation } from './PageNavigation.tsx'
import { useChores } from './useChores.ts'

const choresPerPage = 12

export function ChoreList() {
  const { t } = useTranslation()

  return (
    <Container maxWidth="sm" sx={{ paddingY: { xs: 4, sm: 6 } }}>
      <Stack
        direction="row"
        sx={{ flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', gap: 1.5, marginBottom: 3 }}
      >
        <Typography variant="h2" component="h1">
          {t('chores.title')}
        </Typography>
        <AddChoreButton />
      </Stack>
      <Chores />
    </Container>
  )
}

function Chores() {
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
            <CompleteChoreButton chore={chore} />
          </ChoreCard>
        ))}
      </Stack>
      {pageCount > 1 && <PageNavigation page={page} pageCount={pageCount} onPageChange={goToPage} />}
    </>
  )
}
