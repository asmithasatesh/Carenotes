export function formatTime(iso: string) {
  return new Date(iso).toLocaleTimeString('en-IE', {
    hour: '2-digit',
    minute: '2-digit',
    hourCycle: 'h23',
  })
}

// "today, 09:50", "yesterday, 18:20" or "24 December, 18:20"
export function formatWhen(iso: string) {
  const date = new Date(iso)
  const yesterday = new Date()
  yesterday.setDate(yesterday.getDate() - 1)

  let day = date.toLocaleDateString('en-IE', { day: 'numeric', month: 'long' })
  if (date.toDateString() === new Date().toDateString()) day = 'today'
  if (date.toDateString() === yesterday.toDateString()) day = 'yesterday'

  return `${day}, ${formatTime(iso)}`
}
