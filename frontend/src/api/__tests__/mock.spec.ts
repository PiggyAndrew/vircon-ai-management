import { describe, it, expect } from 'vitest'
import { mockLogin } from '../mock'

describe('mockLogin', () => {
  it('正确账号密码返回对应角色与 token', async () => {
    const res = await mockLogin('hk1', 'Passw0rd!')
    expect(res.user.role).toBe('HkManager')
    expect(res.token).toBeTruthy()
  })

  it('正确账号返回深圳角色', async () => {
    const res = await mockLogin('sz1', 'Passw0rd!')
    expect(res.user.role).toBe('SzMember')
  })

  it('错误密码抛错', async () => {
    await expect(mockLogin('hk1', 'wrong')).rejects.toThrow()
  })

  it('未知账号抛错', async () => {
    await expect(mockLogin('nobody', 'Passw0rd!')).rejects.toThrow()
  })
})
