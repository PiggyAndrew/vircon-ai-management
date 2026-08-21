import { describe, it, expect, beforeEach } from 'vitest'
import {
  allowedNextStatuses,
  createWorkPackage,
  assignWorkPackage,
  changeWorkPackageStatus,
  createTimeEntry,
  loggedHoursOf,
  listWorkPackages
} from '../actions'

// 记录初始数据量，用于增量断言（mock 为模块级单例，避免相互污染）
let initialWpCount = 0

describe('WorkPackage 联动逻辑', () => {
  beforeEach(async () => {
    initialWpCount = (await listWorkPackages({ projectId: 1 })).length
  })

  it('状态流转规则：新建可流转到进行中/已关闭', () => {
    const next = allowedNextStatuses(1)
    expect(next).toContain(2)
    expect(next).toContain(5)
    expect(next).not.toContain(4)
  })

  it('创建工作包后出现在列表且默认状态为新建', async () => {
    const wp = await createWorkPackage({
      projectId: 1,
      typeId: 1,
      subject: '测试工作包',
      estimatedHours: 8
    })
    expect(wp.statusId).toBe(1)
    const list = await listWorkPackages({ projectId: 1 })
    expect(list.length).toBeGreaterThan(initialWpCount)
    expect(list.some((w) => w.subject === '测试工作包')).toBe(true)
  })

  it('非法状态流转被拒绝', async () => {
    const wp = await createWorkPackage({ projectId: 1, typeId: 1, subject: '流转测试' })
    // 新建(1) 不能直接到 已完成(4)
    await expect(changeWorkPackageStatus(wp.id, 4)).rejects.toThrow('不允许')
  })

  it('指派工作包更新负责人', async () => {
    const wp = await createWorkPackage({ projectId: 1, typeId: 1, subject: '指派测试' })
    const assigned = await assignWorkPackage(wp.id, '3')
    expect(assigned.assigneeId).toBe('3')
    expect(assigned.assigneeName).toBe('深圳建模')
  })

  it('记工时后工作包已记工时与进度更新', async () => {
    const wp = await createWorkPackage({ projectId: 1, typeId: 1, subject: '工时测试', estimatedHours: 10 })
    await createTimeEntry({ workPackageId: wp.id, projectId: 1, hours: 5, spentOn: '2026-08-01' }, '3')
    const logged = loggedHoursOf(wp.id)
    expect(logged).toBe(5)
    // 进度 = 5/10 = 50%
    const updated = (await listWorkPackages({ projectId: 1 })).find((w) => w.id === wp.id)!
    expect(updated.percentDone).toBe(50)
    expect(updated.loggedHours).toBe(5)
  })
})
