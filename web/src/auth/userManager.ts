import { UserManager } from 'oidc-client-ts'

const home = `${window.location.origin}/`

// Handles the trip to Keycloak and back. Tokens live in sessionStorage, so closing the tab drops them.
export const userManager = new UserManager({
  authority: import.meta.env.VITE_KEYCLOAK_REALM_URL ?? 'http://localhost:8080/realms/carenotes',
  client_id: 'carenotes-web',
  redirect_uri: home,
  post_logout_redirect_uri: home,
})

export async function getAccessToken() {
  let user = await userManager.getUser()
  // Tokens last a few minutes. Renew here too, in case the phone was asleep at renewal time.
  if (user?.expired) user = await userManager.signinSilent().catch(() => null)
  return user?.access_token
}
