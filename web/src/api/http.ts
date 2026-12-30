export class ApiError extends Error {
  readonly status: number

  constructor(status: number) {
    super(`The API answered with ${status}`)
    this.status = status
  }
}

// fetch only fails when there is no answer at all, so check the status ourselves.
export async function request(url: string, options?: RequestInit) {
  const response = await fetch(url, options)
  if (!response.ok) throw new ApiError(response.status)
  return response.json()
}
