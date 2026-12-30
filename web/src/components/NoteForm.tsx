import { useState, type SubmitEvent } from 'react'

const topics = ['Meds', 'Meals', 'Personal care', 'Mood', 'Risks']

interface NoteFormProps {
  onSave: (text: string) => void
  isSaving: boolean
  errorMessage?: string
}

export function NoteForm({ onSave, isSaving, errorMessage }: NoteFormProps) {
  const [text, setText] = useState('')
  const [covered, setCovered] = useState<string[]>([])

  const trimmed = text.trim()

  function toggleTopic(topic: string) {
    setCovered((current) =>
      current.includes(topic)
        ? current.filter((item) => item !== topic)
        : [...current, topic],
    )
  }

  function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault()
    if (trimmed === '' || isSaving) return
    onSave(trimmed)
  }

  return (
    <form className="note-form" onSubmit={handleSubmit}>
      <div className="note-form-body">
        <label htmlFor="note">What happened on this visit?</label>
        <p id="note-hint" className="muted">
          Write it the way you would in the book.
        </p>
        <textarea
          id="note"
          className="note-paper"
          aria-describedby="note-hint"
          value={text}
          onChange={(event) => setText(event.target.value)}
        />

        <fieldset className="topics">
          <legend>Have you covered</legend>
          {topics.map((topic) => (
            <label key={topic} className="topic">
              <input
                type="checkbox"
                checked={covered.includes(topic)}
                onChange={() => toggleTopic(topic)}
              />
              {topic}
            </label>
          ))}
        </fieldset>

        <p className="muted small">
          Names are removed before the AI reads your note. It runs on our own server.
        </p>
      </div>

      <div className="action-bar">
        {errorMessage && (
          <p role="alert" className="error-text">
            {errorMessage}
          </p>
        )}
        <button
          type="submit"
          className="button button-primary"
          disabled={trimmed === '' || isSaving}
        >
          {isSaving ? 'Saving…' : 'Create care record'}
        </button>
      </div>
    </form>
  )
}
