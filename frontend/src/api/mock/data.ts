import { reactive } from 'vue'
import type {
  WorkPackage,
  WorkPackageType,
  WpStatus,
  WpPriority,
  WpVersion,
  WpCategory,
  WorkflowTransition,
  CustomFieldDef,
  Project,
  TimeEntry,
  WikiPage,
  ProjectStatusDef,
  ProjectLifecyclePhase,
  AiAgentRun
} from '../workPackages'

const daysAgo = (d: number, h = 0): string => new Date(Date.now() - d * 86400000 + h * 3600000).toISOString()
const daysAhead = (d: number): string => new Date(Date.now() + d * 86400000).toISOString()

// ---------- 工作流配置 ----------
export const types = reactive<WorkPackageType[]>([])
types.push(
  { id: 1, name: '任务', kind: 'task', isMilestone: false, isDefault: true },
  { id: 2, name: '阶段', kind: 'phase', isMilestone: false, isDefault: false },
  { id: 3, name: '里程碑', kind: 'milestone', isMilestone: true, isDefault: false },
  { id: 4, name: '缺陷', kind: 'bug', isMilestone: false, isDefault: false },
  { id: 5, name: '功能', kind: 'feature', isMilestone: false, isDefault: false },
  { id: 6, name: '用户故事', kind: 'story', isMilestone: false, isDefault: false }
)

export const statuses = reactive<WpStatus[]>([])
statuses.push(
  { id: 1, name: '新建', isClosed: false, isDefault: true, color: '#909399' },
  { id: 2, name: '进行中', isClosed: false, isDefault: false, color: '#409eff' },
  { id: 3, name: '待验收', isClosed: false, isDefault: false, color: '#e6a23c' },
  { id: 4, name: '已完成', isClosed: true, isDefault: false, color: '#67c23a' },
  { id: 5, name: '已关闭', isClosed: true, isDefault: false, color: '#909399' }
)

export const priorities = reactive<WpPriority[]>([])
priorities.push(
  { id: 1, name: '低', position: 1 },
  { id: 2, name: '普通', position: 2 },
  { id: 3, name: '高', position: 3 },
  { id: 4, name: '紧急', position: 4 }
)

export const versions = reactive<WpVersion[]>([])
versions.push(
  { id: 1, projectId: 1, name: '一期', startDate: daysAgo(10), dueDate: daysAhead(30) },
  { id: 2, projectId: 1, name: '二期', startDate: daysAhead(30), dueDate: daysAhead(80) },
  { id: 3, projectId: 2, name: '初始版', startDate: daysAgo(5), dueDate: daysAhead(60) }
)

export const categories = reactive<WpCategory[]>([])
categories.push(
  { id: 1, projectId: 1, name: '建模' },
  { id: 2, projectId: 1, name: '协调' },
  { id: 3, projectId: 2, name: '结构' }
)

export const transitions = reactive<WorkflowTransition[]>([])
transitions.push(
  { id: 1, fromStatusId: 1, toStatusId: 2 },
  { id: 2, fromStatusId: 2, toStatusId: 3 },
  { id: 3, fromStatusId: 3, toStatusId: 4 },
  { id: 4, fromStatusId: 2, toStatusId: 1 },
  { id: 5, fromStatusId: 3, toStatusId: 2 },
  { id: 6, fromStatusId: 1, toStatusId: 5 },
  { id: 7, fromStatusId: 2, toStatusId: 5 },
  { id: 8, fromStatusId: 3, toStatusId: 5 }
)

export const customFields = reactive<CustomFieldDef[]>([])
customFields.push(
  { id: 1, name: '所属专业', fieldType: 'select', possibleValues: ['建筑', '结构', '机电', '综合'] },
  { id: 2, name: 'LOD 等级', fieldType: 'select', possibleValues: ['LOD300', 'LOD350', 'LOD400'] },
  { id: 3, name: '验收备注', fieldType: 'text' }
)

// ---------- 项目 ----------
export const projectStatuses = reactive<ProjectStatusDef[]>([])
projectStatuses.push(
  { id: 1, name: '准备', color: '#909399' },
  { id: 2, name: '进行中', color: '#409eff' },
  { id: 3, name: '已暂停', color: '#e6a23c' },
  { id: 4, name: '已完成', color: '#67c23a' },
  { id: 5, name: '已关闭', color: '#909399' }
)

export const lifecyclePhases = reactive<ProjectLifecyclePhase[]>([])
lifecyclePhases.push(
  { id: 1, name: '启动' },
  { id: 2, name: '规划' },
  { id: 3, name: '执行' },
  { id: 4, name: '收尾' }
)

export const projects = reactive<Project[]>([])
projects.push(
  {
    id: 1,
    identifier: 'DEMO-001',
    name: '示例项目',
    description: '通用项目管理演示项目',
    statusId: 2,
    startDate: daysAgo(20),
    dueDate: daysAhead(60),
    isTemplate: false,
    lifecyclePhaseId: 3,
    clientName: '示例甲方',
    createdAt: daysAgo(20)
  },
  {
    id: 2,
    identifier: 'DEMO-002',
    name: '商业综合体',
    description: '某置业商业综合体 BIM 项目',
    statusId: 2,
    startDate: daysAgo(35),
    dueDate: daysAhead(120),
    isTemplate: false,
    lifecyclePhaseId: 3,
    clientName: '某置业',
    createdAt: daysAgo(35)
  },
  {
    id: 3,
    identifier: 'TMPL-01',
    name: 'BIM 项目模板',
    description: '新建项目时从模板复制工作包结构',
    statusId: 1,
    isTemplate: true,
    lifecyclePhaseId: 1,
    clientName: '',
    createdAt: daysAgo(60)
  }
)

// ---------- 工作包 ----------
const users = [
  { id: '2', name: '香港经理' },
  { id: '3', name: '深圳建模' },
  { id: '5', name: '深圳机电' }
]
const uname = (id?: string) => users.find((u) => u.id === id)?.name

export const workPackages = reactive<WorkPackage[]>([])
workPackages.push(
  { id: 1, projectId: 1, typeId: 2, subject: '项目准备阶段', description: '立项与范围确认', statusId: 4, priorityId: 2, authorId: '2', authorName: '香港经理', startDate: daysAgo(18), dueDate: daysAgo(2), durationDays: 16, estimatedHours: 40, loggedHours: 42, percentDone: 100, createdAt: daysAgo(18), updatedAt: daysAgo(2), customValues: [], watchers: [], journals: [
    { userId: '2', userDisplayName: '香港经理', action: 'create', createdAt: daysAgo(18) },
    { userId: '2', userDisplayName: '香港经理', action: 'status', note: '流转到：已完成', createdAt: daysAgo(2) }
  ] },
  { id: 2, projectId: 1, typeId: 1, parentId: 1, subject: '需求调研', description: '收集甲方需求', statusId: 4, priorityId: 2, assigneeId: '2', assigneeName: uname('2'), authorId: '2', authorName: '香港经理', startDate: daysAgo(18), dueDate: daysAgo(10), durationDays: 8, estimatedHours: 16, loggedHours: 15, percentDone: 100, versionId: 1, createdAt: daysAgo(18), updatedAt: daysAgo(10), customValues: [{ customFieldId: 1, value: '建筑' }], watchers: ['2'], journals: [
    { userId: '2', userDisplayName: '香港经理', action: 'create', createdAt: daysAgo(18) },
    { userId: '2', userDisplayName: '香港经理', action: 'assign', note: '指派给：香港经理', createdAt: daysAgo(15) },
    { userId: '2', userDisplayName: '香港经理', action: 'status', note: '流转到：已完成', createdAt: daysAgo(10) }
  ] },
  { id: 3, projectId: 1, typeId: 1, parentId: 1, subject: '建筑模型初稿', description: '首层至标准层建模', statusId: 2, priorityId: 3, assigneeId: '3', assigneeName: uname('3'), authorId: '2', authorName: '香港经理', startDate: daysAgo(9), dueDate: daysAhead(5), durationDays: 14, estimatedHours: 32, loggedHours: 18, percentDone: 60, versionId: 1, categoryId: 1, customValues: [{ customFieldId: 1, value: '建筑' }, { customFieldId: 2, value: 'LOD350' }], watchers: ['2'], createdAt: daysAgo(9), updatedAt: daysAgo(1), journals: [
    { userId: '2', userDisplayName: '香港经理', action: 'create', createdAt: daysAgo(9) },
    { userId: '2', userDisplayName: '香港经理', action: 'assign', note: '指派给：深圳建模', createdAt: daysAgo(9) },
    { userId: '3', userDisplayName: '深圳建模', action: 'comment', note: '首层完成，标准层进行中', createdAt: daysAgo(2) },
    { userId: '3', userDisplayName: '深圳建模', action: 'time', note: '记录 8h 工时', createdAt: daysAgo(2) }
  ] },
  { id: 4, projectId: 1, typeId: 1, parentId: 1, subject: '结构图纸复核', statusId: 1, priorityId: 2, authorId: '2', authorName: '香港经理', startDate: daysAhead(1), dueDate: daysAhead(8), durationDays: 7, estimatedHours: 16, loggedHours: 0, percentDone: 0, versionId: 1, categoryId: 1, createdAt: daysAgo(3), updatedAt: daysAgo(3), customValues: [], watchers: [], journals: [
    { userId: '2', userDisplayName: '香港经理', action: 'create', createdAt: daysAgo(3) }
  ] },
  { id: 5, projectId: 1, typeId: 4, parentId: 1, subject: '门窗族冲突', description: '门窗与结构梁碰撞', statusId: 3, priorityId: 4, assigneeId: '3', assigneeName: uname('3'), authorId: '3', authorName: '深圳建模', startDate: daysAgo(2), dueDate: daysAhead(2), durationDays: 4, estimatedHours: 8, loggedHours: 5, percentDone: 70, versionId: 2, categoryId: 2, customValues: [], watchers: ['2', '3'], createdAt: daysAgo(2), updatedAt: daysAgo(0), journals: [
    { userId: '3', userDisplayName: '深圳建模', action: 'create', createdAt: daysAgo(2) },
    { userId: '3', userDisplayName: '深圳建模', action: 'comment', note: '已定位 3 处碰撞，正在调整族', createdAt: daysAgo(1) },
    { userId: '2', userDisplayName: '香港经理', action: 'status', note: '流转到：待验收', createdAt: daysAgo(0) }
  ] },
  { id: 6, projectId: 1, typeId: 3, subject: '一期交付里程碑', description: '模型交付甲方', statusId: 1, priorityId: 2, authorId: '2', authorName: '香港经理', startDate: daysAhead(28), dueDate: daysAhead(28), durationDays: 0, estimatedHours: 0, loggedHours: 0, percentDone: 0, versionId: 1, createdAt: daysAgo(5), updatedAt: daysAgo(5), customValues: [], watchers: [], journals: [
    { userId: '2', userDisplayName: '香港经理', action: 'create', createdAt: daysAgo(5) }
  ] },
  { id: 7, projectId: 2, typeId: 1, subject: '机电管线综合', description: '风管/桥架避让', statusId: 2, priorityId: 3, assigneeId: '5', assigneeName: uname('5'), authorId: '2', authorName: '香港经理', startDate: daysAgo(6), dueDate: daysAhead(10), durationDays: 16, estimatedHours: 40, loggedHours: 22, percentDone: 55, versionId: 3, categoryId: 3, customValues: [{ customFieldId: 1, value: '机电' }], watchers: ['2'], createdAt: daysAgo(6), updatedAt: daysAgo(1), journals: [
    { userId: '2', userDisplayName: '香港经理', action: 'create', createdAt: daysAgo(6) },
    { userId: '5', userDisplayName: '深圳机电', action: 'comment', note: '风管避让完成，桥架调整中', createdAt: daysAgo(1) }
  ] },
  { id: 8, projectId: 2, typeId: 4, subject: '风管穿梁碰撞', statusId: 1, priorityId: 2, assigneeId: '5', assigneeName: uname('5'), authorId: '5', authorName: '深圳机电', startDate: daysAhead(2), dueDate: daysAhead(6), durationDays: 4, estimatedHours: 8, loggedHours: 0, percentDone: 0, versionId: 3, createdAt: daysAgo(2), updatedAt: daysAgo(2), customValues: [], watchers: [], journals: [
    { userId: '5', userDisplayName: '深圳机电', action: 'create', createdAt: daysAgo(2) }
  ] }
)

export const timeEntries = reactive<TimeEntry[]>([])
timeEntries.push(
  { id: 1, workPackageId: 3, projectId: 1, userId: '3', userDisplayName: '深圳建模', spentOn: daysAgo(3), hours: 8, comment: '建模', createdAt: daysAgo(3) },
  { id: 2, workPackageId: 3, projectId: 1, userId: '3', userDisplayName: '深圳建模', spentOn: daysAgo(2), hours: 8, comment: '', createdAt: daysAgo(2) },
  { id: 3, workPackageId: 5, projectId: 1, userId: '3', userDisplayName: '深圳建模', spentOn: daysAgo(1), hours: 5, comment: '冲突排查', createdAt: daysAgo(1) },
  { id: 4, workPackageId: 7, projectId: 2, userId: '5', userDisplayName: '深圳机电', spentOn: daysAgo(2), hours: 8, comment: '综合排布', createdAt: daysAgo(2) },
  { id: 5, workPackageId: 7, projectId: 2, userId: '5', userDisplayName: '深圳机电', spentOn: daysAgo(1), hours: 8, comment: '', createdAt: daysAgo(1) }
)

export const wikiPages = reactive<WikiPage[]>([])
wikiPages.push(
  { id: 1, projectId: 1, title: '项目说明', content: '# 示例项目\n\n这是通用项目管理演示项目，用于验证工作包各视图联动。', version: 2, authorId: '2', updatedAt: daysAgo(2) },
  { id: 2, projectId: 1, title: '建模规范', content: '## 命名规范\n\n- 模型文件：`{项目号}_{专业}_{版本}.rvt`\n- LOD 等级需在自定义字段标注', version: 1, authorId: '2', updatedAt: daysAgo(5) }
)

export const aiAgents = [
  { name: 'assign-dispatcher', displayName: 'AI 协助派单', description: '按技能与负荷建议负责人' },
  { name: 'contract-parser', displayName: 'AI 读合同建任务', description: '解析合同生成工作包树与时间节点' },
  { name: 'summary', displayName: 'AI 摘要', description: '生成工作包摘要' }
]

export const aiRuns = reactive<AiAgentRun[]>([])
