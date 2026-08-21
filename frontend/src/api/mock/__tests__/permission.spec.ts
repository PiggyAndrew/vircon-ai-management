import { describe, it, expect } from 'vitest'
import { rolesToPermissions, buildProjectPermissions, hasPermission } from '../permissions'
import { roles } from '../admin'
import type { PermissionKey } from '../../types'

describe('权限模型（基层）', () => {
  it('内置角色包含预期权限', () => {
    const admin = roles.find((r) => r.builtinKind === 'admin')!
    const reader = roles.find((r) => r.builtinKind === 'reader')!
    expect(admin.permissions).toContain('add_work_packages')
    expect(admin.permissions).toContain('manage_members')
    // 只读角色不应有写权限
    expect(reader.permissions).toContain('view_work_packages')
    expect(reader.permissions).not.toContain('add_work_packages')
    expect(reader.permissions).not.toContain('change_work_package_status')
  })

  it('rolesToPermissions 汇总多个角色的权限为并集', () => {
    const memberRole = roles.find((r) => r.builtinKind === 'member')!
    const readerRole = roles.find((r) => r.builtinKind === 'reader')!
    const { permissions } = rolesToPermissions([memberRole.id, readerRole.id])
    expect(permissions.has('view_work_packages')).toBe(true)
    expect(permissions.has('log_time')).toBe(true) // 成员可记工时
    expect(permissions.has('edit_work_packages')).toBe(false) // 成员不可改任务
    expect(permissions.has('manage_members')).toBe(false) // 两个都没有
  })

  it('buildProjectPermissions 按用户在项目的角色推导权限', () => {
    const memberRole = roles.find((r) => r.builtinKind === 'member')!
    const perms = buildProjectPermissions(1, 'user-x', [
      { userId: 'user-x', roleIds: [memberRole.id] }
    ])
    expect(perms.projectId).toBe(1)
    expect(hasPermission(perms.permissions, 'add_work_package_comments')).toBe(true)
    expect(hasPermission(perms.permissions, 'edit_work_packages')).toBe(false)
    expect(hasPermission(perms.permissions, 'edit_project')).toBe(false)
  })

  it('非项目成员无任何权限', () => {
    const perms = buildProjectPermissions(1, 'outsider', [
      { userId: 'user-x', roleIds: [1] }
    ])
    expect(perms.permissions.size).toBe(0)
    expect(hasPermission(perms.permissions, 'view_work_packages')).toBe(false)
  })

  it('权限集可动态判断（hasPermission）', () => {
    const { permissions } = rolesToPermissions([roles.find((r) => r.builtinKind === 'admin')!.id])
    const keys: PermissionKey[] = ['add_work_packages', 'edit_work_packages', 'change_work_package_status', 'assign_work_packages', 'log_time', 'edit_wiki_pages', 'manage_members']
    keys.forEach((k) => expect(hasPermission(permissions, k)).toBe(true))
  })
})
