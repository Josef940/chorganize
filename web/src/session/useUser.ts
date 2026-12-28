import { useQuery } from '@tanstack/react-query'

export interface User {
  name: string | null
  email: string | null
}

async function fetchUser(): Promise<User | null> {
  const response = await fetch('/bff/user')

  if (response.status === 401) {
    return null
  }

  if (!response.ok) {
    throw new Error(`Loading the user failed with status ${response.status}.`)
  }

  return response.json()
}

/** The user is null when nobody is logged in. */
export function useUser() {
  return useQuery({ queryKey: ['user'], queryFn: fetchUser })
}

export function getDisplayName(user: User): string {
  return user.name ?? user.email ?? ''
}
