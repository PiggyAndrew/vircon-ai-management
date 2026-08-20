import { describe, it, expect } from 'vitest'
import { normalizeProjectStatus, projectStatusTagType, PROJECT_STATUSES } from '../projects'
import { mockProjects, createMockProject, updateMockProject } from '../mock'

describe('normalizeProjectStatus', () => {
  it('数字枚举转中文名', () => {
    expect(normalizeProjectStatus(0)).toBe('准备')
    expect(normalizeProjectStatus(1)).toBe('建模')
    expect(normalizeProjectStatus(4)).toBe('交付')
  })

  it('中文字符串原样通过', () => {
    expect(normalizeProjectStatus('碰撞')).toBe('碰撞')
    expect(normalizeProjectStatus('竣工')).toBe('竣工')
  })

  it('未知值兜底 准备', () => {
    expect(normalizeProjectStatus(99)).toBe('准备')
    expect(normalizeProjectStatus('乱写')).toBe('准备')
  })
})

describe('projectStatusTagType', () => {
  it('全部状态返回合法 tag 类型', () => {
    const valid = ['info', 'primary', 'warning', 'success']
    for (const status of PROJECT_STATUSES) {
      expect(valid).toContain(projectStatusTagType(status))
    }
  })
})

describe('mockProjects', () => {
  it('返回种子项目且 code 唯一', async () => {
    const rows = await mockProjects()
    expect(rows.length).toBeGreaterThanOrEqual(3)
    const codes = rows.map((p) => p.code)
    expect(new Set(codes).size).toBe(codes.length)
  })
})

describe('createMockProject', () => {
  it('重复编码被拒绝', async () => {
    await expect(
      createMockProject({ code: 'DEMO-001', name: '重复项目', clientName: 'x', status: '准备' })
    ).rejects.toThrow('项目编码已存在')
  })

  it('新建成功 id 自增且字段回填', async () => {
    const row = await createMockProject({
      code: 'TEST-100',
      name: '测试项目',
      clientName: '测试甲方',
      status: '建模',
      startDate: '2026-08-01',
      endDate: '2026-12-31'
    })
    expect(row.id).toBeGreaterThan(3)
    expect(row.status).toBe('建模')
    expect(row.startDate).toBe('2026-08-01')
  })
})

describe('updateMockProject', () => {
  it('不存在的项目被拒绝', async () => {
    await expect(updateMockProject(999, { name: '改名' })).rejects.toThrow('项目不存在')
  })

  it('更新自己新建的项目生效', async () => {
    const created = await createMockProject({ code: 'TEST-200', name: '原名', clientName: 'y', status: '准备' })
    const row = await updateMockProject(created.id, { name: '新名', status: '竣工' })
    expect(row.name).toBe('新名')
    expect(row.status).toBe('竣工')
  })
})
