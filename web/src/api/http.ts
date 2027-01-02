import { getAccessToken } from '../auth/userManager'

export class ApiError extends Error {
  readonly status: number

  constructor(status: number) {
    super(`The API answered with ${status}`)
    this.status = status
  }
}

// Every API call goes through here, so every call carries the token.
// fetch only fails when there is no answer at all, so check the status ourselves.
export async function request(url: string, options?: RequestInit) {
  const headers = new Headers(options?.headers)
  const token = await getAccessToken()
  if (token) headers.set('Authorization', `Bearer ${token}`)

  const response = await fetch(url, { ...options, headers })
  if (!response.ok) throw new ApiError(response.status)
  return response.json()
}
