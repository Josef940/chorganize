import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../api/callApi.ts'
import { getToday } from './dates.ts'
import { choresQueryKey } from './useChores.ts'

async function completeChoreToday(choreId: string): Promise<void> {
  const response = await callApi(`/api/chores/${choreId}/completions`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ completedOn: getToday() }),
  })

  // The chore was already completed today, for example in another tab, so there is nothing left to do.
  const isAlreadyCompleted = response.status === 409
  if (!response.ok && !isAlreadyCompleted) {
    throw new Error(`Completing the chore failed with status ${response.status}.`)
  }
}

export function useCompleteChore() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: completeChoreToday,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: choresQueryKey }),
  })
}
