import Stack from '@mui/material/Stack'
import { useTranslation } from 'react-i18next'
import { ChoreCard } from '../chores/ChoreCard.tsx'

/** Shows visitors what the app does before they log in. These are never the user's own chores. */
export function ExampleChores() {
  const { t } = useTranslation()

  return (
    <Stack
      component="ul"
      spacing={1.5}
      aria-label={t('frontPage.exampleChores.label')}
      sx={{ listStyle: 'none', margin: 0, padding: 0 }}
    >
      <ChoreCard
        name={t('frontPage.exampleChores.bedsheets')}
        intervalCount={3}
        intervalUnit="Weeks"
        daysUntilDue={-2}
      />
      <ChoreCard name={t('frontPage.exampleChores.plants')} intervalCount={5} intervalUnit="Days" daysUntilDue={0} />
      <ChoreCard name={t('frontPage.exampleChores.oven')} intervalCount={2} intervalUnit="Months" daysUntilDue={12} />
    </Stack>
  )
}
