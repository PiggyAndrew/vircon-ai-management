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

// mock 登录（阶段 A，后端未就绪前用）
const accounts: Record<string, { password: string; user: AuthUser }> = {
  admin: {
    password: 'Passw0rd!',
    user: { userId: '1', username: 'admin', displayName: '公司管理员', role: 'CompanyAdmin', teamId: null }
  },
  hk1: {
    password: 'Passw0rd!',
    user: { userId: '2', username: 'hk1', displayName: '香港经理', role: 'HkManager', teamId: 1 }
  },
  sz1: {
    password: 'Passw0rd!',
    user: { userId: '3', username: 'sz1', displayName: '深圳建模', role: 'SzMember', teamId: 2 }
  },
  client: {
    password: 'Passw0rd!',
    user: { userId: '4', username: 'client', displayName: '甲方只读', role: 'ClientViewer', teamId: null }
  }
}

export async function login(username: string, password: string): Promise<AuthResult> {
  await new Promise((r) => setTimeout(r, 200))
  const acc = accounts[username]
  if (!acc || acc.password !== password) throw new Error('用户名或密码错误')
  return { token: `mock-token-${username}`, user: acc.user }
}
