import http from './http/httpClient'

export interface AuthUser {
  userId: string
  username: string
  displayName: string
  role: string
  teamId?: number | null
}

export interface AuthResult {
  token: string
  user: AuthUser
}

export interface LoginRequest {
  username: string
  password: string
}

// 真实后端登录：POST /api/auth/login
export async function login(username: string, password: string): Promise<AuthResult> {
  return await http.post('/api/auth/login', { username, password })
}

// GET /api/auth/me：校验当前 token 并刷新用户信息
export async function me(): Promise<AuthUser> {
  const data = await http.get('/api/auth/me')
  return {
    userId: data.userId,
    username: data.username,
    displayName: data.displayName,
    role: data.role,
    teamId: data.teamId
  }
}