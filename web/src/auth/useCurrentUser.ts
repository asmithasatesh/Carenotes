import { useAuth } from 'react-oidc-context'

export function useCurrentUser() {
  const { user } = useAuth()
  const roles = (user?.profile.roles ?? []) as string[]

  // Only for deciding what to show. The API does the real checks.
  return {
    name: user?.profile.name ?? '',
    isCarer: roles.includes('Carer'),
  }
}
