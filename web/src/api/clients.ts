import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import type { Client } from '../types/client'
import type { Note } from '../types/note'
import { request } from './http'

export function useClients() {
  return useQuery<Client[]>({
    queryKey: ['clients'],
    queryFn: () => request('/api/clients'),
  })
}

export function useClient(id: number) {
  return useQuery<Client>({
    queryKey: ['clients', id],
    queryFn: () => request(`/api/clients/${id}`),
  })
}

export function useNotes(clientId: number) {
  return useQuery<Note[]>({
    queryKey: ['clients', clientId, 'notes'],
    queryFn: () => request(`/api/clients/${clientId}/notes`),
  })
}

export function useSaveNote() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({ visitId, text }: { visitId: number; text: string }) =>
      request(`/api/visits/${visitId}/note`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ text }),
      }),
    // Everything under 'clients' is now out of date, so fetch it again.
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['clients'] }),
  })
}
