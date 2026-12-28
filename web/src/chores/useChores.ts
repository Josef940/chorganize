import { useQuery } from '@tanstack/react-query'
import { callApi } from '../api/callApi.ts'

export type IntervalUnit = 'Days' | 'Weeks' | 'Months'

export interface Chore {
  id: string
  name: string
  intervalCount: number
  intervalUnit: IntervalUnit
  /** A date like 2026-12-28, or null if the chore has never been completed. */
  lastCompletedOn: string | null
  /** A date like 2026-12-28, or null if the chore has never been completed and is due now. */
  dueOn: string | null
}

export const choresQueryKey = ['chores']

async function fetchChores(): Promise<Chore[]> {
  const response = await callApi('/api/chores')

  if (!response.ok) {
    throw new Error(`Loading the chores failed with status ${response.status}.`)
  }

  return response.json()
}

export function useChores() {
  return useQuery({ queryKey: choresQueryKey, queryFn: fetchChores })
}
