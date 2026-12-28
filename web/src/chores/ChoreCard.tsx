import Box from '@mui/material/Box'
import Card from '@mui/material/Card'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { DueChip } from './DueChip.tsx'
import type { IntervalUnit } from './useChores.ts'

interface ChoreCardProps {
  name: string
  intervalCount: number
  intervalUnit: IntervalUnit
  /** Negative when the chore is overdue, or null if it has never been completed. */
  daysUntilDue: number | null
  /** What the user can do with the chore. */
  children?: ReactNode
}

export function ChoreCard({ name, intervalCount, intervalUnit, daysUntilDue, children }: ChoreCardProps) {
  const { t } = useTranslation()
  // On a phone there isn't room for the action next to the name, so it moves to its own line with the due date.
  const phoneNameWidth = children ? '100%' : '110px'

  return (
    <Card component="li" sx={{ padding: 2.5 }}>
      <Stack
        direction="row"
        sx={{ flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', columnGap: 2, rowGap: 1.5 }}
      >
        <Box sx={{ flexGrow: 1, flexBasis: { xs: phoneNameWidth, sm: '110px' }, minWidth: 0 }}>
          <Typography sx={{ fontWeight: 600, overflowWrap: 'anywhere' }}>{name}</Typography>
          <Typography variant="body2" color="textSecondary">
            {t(`chores.interval${intervalUnit}`, { count: intervalCount })}
          </Typography>
        </Box>
        <DueChip daysUntilDue={daysUntilDue} />
        {children}
      </Stack>
    </Card>
  )
}
