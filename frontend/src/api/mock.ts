import type { AuthResult } from './auth'

const users: Record<string, { password: string; token: string; user: AuthResult['user'] }> = {
  admin: {
    password: 'Passw0rd!',
    token: 'mock-token-admin',
    user: { userId: '1', username: 'admin', displayName: '管理员', role: 'CompanyAdmin', teamId: null }
  },
  hk1: {
    password: 'Passw0rd!',
    token: 'mock-token-hk1',
    user: { userId: '2', username: 'hk1', displayName: '香港经理', role: 'HkManager', teamId: 1 }
  },
  sz1: {
    password: 'Passw0rd!',
    token: 'mock-token-sz1',
    user: { userId: '3', username: 'sz1', displayName: '深圳建模', role: 'SzMember', teamId: 2 }
  },
  client: {
    password: 'Passw0rd!',
    token: 'mock-token-client',
    user: { userId: '4', username: 'client', displayName: '甲方只读', role: 'ClientViewer', teamId: null }
  }
}

export async function mockLogin(username: string, password: string): Promise<AuthResult> {
  const u = users[username]
  if (!u || u.password !== password) {
    throw new Error('用户名或密码错误')
  }
  return Promise.resolve({ token: u.token, user: u.user })
}
