import http from './http'
import { mockLogin } from './mock'
import type { UserInfo } from '../stores/user'

const useMock = import.meta.env.VITE_USE_MOCK === 'true'

export interface AuthResult {
  token: string
  user: UserInfo
}

export async function login(username: string, password: string): Promise<AuthResult> {
  if (useMock) return mockLogin(username, password)
  return http.post('/auth/login', { username, password }) as Promise<AuthResult>
}

export async function getMe(): Promise<UserInfo> {
  return http.get('/auth/me') as Promise<UserInfo>
}
