import { useState, type SubmitEvent } from 'react'

interface NoteFormProps {
  onSave: (text: string) => void
}

export function NoteForm({ onSave }: NoteFormProps) {
  const [text, setText] = useState('')

  function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault()

    const trimmed = text.trim()
    if (trimmed === '') return

    onSave(trimmed)
    setText('')
  }

  return (
    <form onSubmit={handleSubmit}>
      <label htmlFor="note">New note</label>
      <textarea
        id="note"
        value={text}
        onChange={(event) => setText(event.target.value)}
      />
      <button type="submit">Save note</button>
    </form>
  )
}
