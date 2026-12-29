import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../api/callApi.ts'
import { choresQueryKey } from './useChores.ts'

export interface Completion {
  choreId: string
  /** A date like 2026-12-28. */
  completedOn: string
}

async function undoCompletion({ choreId, completedOn }: Completion): Promise<void> {
  const response = await callApi(`/api/chores/${choreId}/completions/${completedOn}`, { method: 'DELETE' })

  // The completion was already undone, for example in another tab, so there is nothing left to do.
  const isAlreadyUndone = response.status === 404
  if (!response.ok && !isAlreadyUndone) {
    throw new Error(`Undoing the completion failed with status ${response.status}.`)
  }
}

interface UndoCompletionOptions {
  onUndone: () => void
  onFailed: () => void
}

export function useUndoCompletion({ onUndone, onFailed }: UndoCompletionOptions) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: undoCompletion,
    onSuccess: () => {
      onUndone()
      return queryClient.invalidateQueries({ queryKey: choresQueryKey })
    },
    onError: onFailed,
  })
}
