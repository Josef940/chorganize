const millisecondsPerDay = 24 * 60 * 60 * 1000

/** Returns today's date where the user is, like 2026-12-28. */
export function getToday(): string {
  const now = new Date()
  const month = String(now.getMonth() + 1).padStart(2, '0')
  const day = String(now.getDate()).padStart(2, '0')
  return `${now.getFullYear()}-${month}-${day}`
}

/** Returns a negative number when the date has passed. */
export function getDaysUntil(date: string): number {
  // Dates without a time are read as UTC, where every day has 24 hours, so daylight saving time can't affect this.
  return (Date.parse(date) - Date.parse(getToday())) / millisecondsPerDay
}
