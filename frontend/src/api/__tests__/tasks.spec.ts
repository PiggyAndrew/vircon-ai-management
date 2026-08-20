import { describe, it, expect } from 'vitest'
import {
  canTransition,
  resolveTaskStatus,
  slaInfo,
  TASK_STATUS,
  TASK_TRANSITIONS
} from '../tasks'
import {
  mockTasks,
  createMockTask,
  assignMockTask,
  changeMockTaskStatus,
  mockMembers
} from '../mock'

describe('canTransition 状态机（与后端 TaskStateMachine 一致）', () => {
  it('合法流转全部允许', () => {
    expect(canTransition('Todo', 'InProgress')).toBe(true)
    expect(canTransition('Todo', 'Blocked')).toBe(true)
    expect(canTransition('InProgress', 'Review')).toBe(true)
    expect(canTransition('InProgress', 'Blocked')).toBe(true)
    expect(canTransition('Review', 'Done')).toBe(true)
    expect(canTransition('Review', 'Blocked')).toBe(true)
    expect(canTransition('Done', 'Blocked')).toBe(true)
    expect(canTransition('Blocked', 'Todo')).toBe(true)
    expect(canTransition('Blocked', 'Done')).toBe(true)
  })

  it('非法流转全部拒绝', () => {
    expect(canTransition('Todo', 'Done')).toBe(false)
    expect(canTransition('Todo', 'Review')).toBe(false)
    expect(canTransition('Done', 'Todo')).toBe(false)
    expect(canTransition('Done', 'InProgress')).toBe(false)
    expect(canTransition('Review', 'InProgress')).toBe(false)
  })

  it('自转移拒绝', () => {
    for (const name of Object.keys(TASK_TRANSITIONS) as (keyof typeof TASK_TRANSITIONS)[]) {
      expect(canTransition(name, name)).toBe(false)
    }
  })

  it('TASK_STATUS 的 code 与 0-4 一一对应', () => {
    expect(TASK_STATUS.Todo.code).toBe(0)
    expect(TASK_STATUS.Blocked.code).toBe(4)
    expect(new Set(Object.values(TASK_STATUS).map((m) => m.code)).size).toBe(5)
  })
})

describe('resolveTaskStatus', () => {
  it('数字 code 正确反查状态名', () => {
    expect(resolveTaskStatus({ taskStatus: 0, statusName: '' })).toBe('Todo')
    expect(resolveTaskStatus({ taskStatus: 1, statusName: '' })).toBe('InProgress')
    expect(resolveTaskStatus({ taskStatus: 4, statusName: '' })).toBe('Blocked')
  })

  it('数字越界时回退 statusName', () => {
    expect(resolveTaskStatus({ taskStatus: 9, statusName: 'Review' })).toBe('Review')
  })

  it('数字与名称均非法时兜底 Todo', () => {
    expect(resolveTaskStatus({ taskStatus: 9, statusName: '乱码' })).toBe('Todo')
  })
})

describe('slaInfo', () => {
  const now = new Date('2026-08-20T12:00:00Z').getTime()

  it('未到期：剩余天与小时', () => {
    const deadline = new Date(now + 2 * 86400000 + 3 * 3600000).toISOString()
    const info = slaInfo(deadline, now)
    expect(info.overdue).toBe(false)
    expect(info.days).toBe(2)
    expect(info.hours).toBe(3)
    expect(info.text).toBe('剩 2天3小时')
  })

  it('已到期：逾期天与小时', () => {
    const deadline = new Date(now - 86400000).toISOString()
    const info = slaInfo(deadline, now)
    expect(info.overdue).toBe(true)
    expect(info.text).toBe('逾期 1天0小时')
  })

  it('不足 1 小时：仅显示分钟', () => {
    const deadline = new Date(now + 30 * 60000).toISOString()
    expect(slaInfo(deadline, now).text).toBe('剩 30分钟')
  })

  it('无效日期：显示占位符', () => {
    expect(slaInfo('not-a-date', now).text).toBe('—')
  })
})

describe('mockTasks 过滤', () => {
  it('按项目过滤', async () => {
    const rows = await mockTasks({ projectId: 1 })
    expect(rows.length).toBeGreaterThan(0)
    for (const t of rows) expect(t.projectId).toBe(1)
  })

  it('按执行人过滤', async () => {
    const rows = await mockTasks({ assigneeId: '3' })
    expect(rows.length).toBeGreaterThan(0)
    for (const t of rows) expect(t.assignedToId).toBe('3')
  })

  it('状态传数字与名称结果一致', async () => {
    const byCode = await mockTasks({ status: 3 })
    const byName = await mockTasks({ status: 'Done' })
    expect(byCode.map((t) => t.id)).toEqual(byName.map((t) => t.id))
    for (const t of byCode) expect(t.statusName).toBe('Done')
  })

  it('无查询参数返回全量种子', async () => {
    const rows = await mockTasks()
    expect(rows.length).toBeGreaterThanOrEqual(8)
  })
})

describe('createMockTask 派单门槛', () => {
  it('齐备度 80% 的项目创建任务被 409 门槛拦截', async () => {
    await expect(
      createMockTask({ projectId: 2, title: '测试任务', stdHours: 4, slaDeadline: '2026-09-01T00:00:00Z' })
    ).rejects.toThrow('资料齐备度未达95%，禁止派单')
  })

  it('齐备度 100% 的项目创建成功并记录当时值', async () => {
    const row = await createMockTask({
      projectId: 1,
      title: '门槛通过的任务',
      stdHours: 2,
      slaDeadline: '2026-09-01T00:00:00Z'
    })
    expect(row.readinessAtCreation).toBe(100)
    expect(row.docReadinessGateOk).toBe(true)
    expect(row.taskStatus).toBe(0)
  })
})

describe('assignMockTask', () => {
  it('指派给非 SzMember 被拒绝', async () => {
    await expect(assignMockTask(1, '2')).rejects.toThrow('执行人必须是深圳团队角色（SzMember）')
  })

  it('指派给 SzMember 成功并更新执行人', async () => {
    const row = await assignMockTask(2, '5')
    expect(row.assignedToId).toBe('5')
    expect(row.assigneeName).toBe('深圳机电')
  })
})

describe('changeMockTaskStatus', () => {
  it('Todo → Done 非法流转被拒绝', async () => {
    await expect(changeMockTaskStatus(2, 'Done')).rejects.toThrow('非法状态流转')
  })

  it('Todo → InProgress 合法流转成功', async () => {
    const row = await changeMockTaskStatus(6, 'InProgress')
    expect(row.statusName).toBe('InProgress')
    expect(row.taskStatus).toBe(1)
  })

  it('传数字 code 与名称等效', async () => {
    const row = await changeMockTaskStatus(6, 4)
    expect(row.statusName).toBe('Blocked')
  })
})

describe('mockMembers', () => {
  it('按角色过滤 SzMember', async () => {
    const rows = await mockMembers('SzMember')
    expect(rows.length).toBe(2)
    for (const m of rows) expect(m.role).toBe('SzMember')
  })

  it('无过滤返回全部成员', async () => {
    const rows = await mockMembers()
    expect(rows.length).toBe(3)
  })
})
