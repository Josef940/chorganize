import { useState } from 'react'
import type { Message } from './ChoreMessage.tsx'

interface ShownMessage {
  /** Different for each message, so a new message gets its full time on the screen. */
  id: number
  message: Message
  isOpen: boolean
}

/** Keeps the message after it's closed, so its text doesn't disappear while it fades out. */
export function useChoreMessage() {
  const [shownMessage, setShownMessage] = useState<ShownMessage | null>(null)

  function showMessage(message: Message) {
    setShownMessage((previous) => ({ id: (previous?.id ?? 0) + 1, message, isOpen: true }))
  }

  function closeMessage() {
    setShownMessage((previous) => previous && { ...previous, isOpen: false })
  }

  return { shownMessage, showMessage, closeMessage }
}
