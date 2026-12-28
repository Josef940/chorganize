import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../api/callApi.ts'
import { choresQueryKey, type IntervalUnit } from './useChores.ts'

export interface NewChore {
  name: string
  intervalCount: number
  intervalUnit: IntervalUnit
  /** A date like 2026-12-28, or null if the chore is due now. */
  lastCompletedOn: string | null
}

async function createChore(newChore: NewChore): Promise<void> {
  const response = await callApi('/api/chores', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(newChore),
  })

  if (!response.ok) {
    throw new Error(`Creating the chore failed with status ${response.status}.`)
  }
}

export function useCreateChore() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: createChore,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: choresQueryKey }),
  })
}
