import Box from '@mui/material/Box'
import Card from '@mui/material/Card'
import Chip from '@mui/material/Chip'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { useTranslation } from 'react-i18next'

/** Shows visitors what the app does before they log in. These are never the user's own chores. */
export function ExampleChores() {
  const { t } = useTranslation()
  const chores = [
    { key: 'bedsheets', dueColor: 'secondary', dueVariant: 'filled' },
    { key: 'plants', dueColor: 'primary', dueVariant: 'outlined' },
    { key: 'oven', dueColor: 'default', dueVariant: 'outlined' },
  ] as const

  return (
    <Stack
      component="ul"
      spacing={1.5}
      aria-label={t('frontPage.exampleChores.label')}
      sx={{ listStyle: 'none', margin: 0, padding: 0 }}
    >
      {chores.map(({ key, dueColor, dueVariant }) => (
        <Card key={key} component="li" sx={{ padding: 2.5 }}>
          <Stack direction="row" spacing={2} sx={{ alignItems: 'center', justifyContent: 'space-between' }}>
            <Box sx={{ minWidth: 0 }}>
              <Typography sx={{ fontWeight: 600 }}>{t(`frontPage.exampleChores.${key}.name`)}</Typography>
              <Typography variant="body2" color="textSecondary">
                {t(`frontPage.exampleChores.${key}.interval`)}
              </Typography>
            </Box>
            <Chip
              label={t(`frontPage.exampleChores.${key}.due`)}
              color={dueColor}
              variant={dueVariant}
              sx={{ fontWeight: 600 }}
            />
          </Stack>
        </Card>
      ))}
    </Stack>
  )
}
