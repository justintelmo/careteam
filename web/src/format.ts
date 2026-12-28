// A date without a time parses as UTC midnight, so format it in UTC or it can show the previous day.
export const formatDate = (date: string) => new Date(date).toLocaleDateString(undefined, { timeZone: 'UTC' })

export const formatDateTime = (timestamp: string) => new Date(timestamp).toLocaleString()
