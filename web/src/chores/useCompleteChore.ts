import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../api/callApi.ts'
import { getToday } from './dates.ts'
import { choresQueryKey, type Chore } from './useChores.ts'

/** Returns the chore with its new due date, or null if it was already completed today. */
async function completeChoreToday(choreId: string): Promise<Chore | null> {
  const response = await callApi(`/api/chores/${choreId}/completions`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ completedOn: getToday() }),
  })

  // The chore was already completed today, for example in another tab, so there is nothing left to do.
  if (response.status === 409) {
    return null
  }

  if (!response.ok) {
    throw new Error(`Completing the chore failed with status ${response.status}.`)
  }

  return response.json()
}

/** onCompleted is called with the new due date, before the list has been updated. */
export function useCompleteChore(onCompleted: (completedChore: Chore) => void) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: completeChoreToday,
    onSuccess: (completedChore) => {
      if (completedChore) {
        onCompleted(completedChore)
      }
      return queryClient.invalidateQueries({ queryKey: choresQueryKey })
    },
  })
}
