// WorkPackage 通用项目管理领域类型（对齐 OpenProject 设计）

export type WorkPackageTypeKind = 'task' | 'phase' | 'milestone' | 'bug' | 'feature' | 'story'

export interface WorkPackageType {
  id: number
  name: string
  kind: WorkPackageTypeKind
  isMilestone: boolean
  isDefault: boolean
}

export interface WpStatus {
  id: number
  name: string
  isClosed: boolean
  isDefault: boolean
  color: string
}

export interface WpPriority {
  id: number
  name: string
  position: number
}

export interface WpVersion {
  id: number
  projectId: number
  name: string
  startDate?: string
  dueDate?: string
  description?: string
}

export interface WpCategory {
  id: number
  projectId: number
  name: string
}

export interface WorkflowTransition {
  id: number
  fromStatusId: number
  toStatusId: number
  roleName?: string
}

export interface CustomFieldDef {
  id: number
  name: string
  fieldType: 'text' | 'number' | 'date' | 'select' | 'bool'
  possibleValues?: string[]
}

export interface CustomValue {
  customFieldId: number
  value: string
}

export interface WorkPackageRelation {
  id: number
  fromId: number
  toId: number
  relationType: 'precedes' | 'follows' | 'blocks' | 'is_blocked_by' | 'duplicates' | 'duplicated_by'
}

export interface WpJournal {
  id?: number
  workPackageId?: number
  userId?: string
  userDisplayName?: string
  action: 'create' | 'update' | 'status' | 'assign' | 'comment' | 'time' | 'priority' | 'dates'
  note?: string
  createdAt: string
}

export interface WpWatcher {
  workPackageId: number
  userId: string
}

export interface WorkPackage {
  id: number
  projectId: number
  parentId?: number
  typeId: number
  subject: string
  description?: string
  statusId: number
  priorityId: number
  assigneeId?: string
  assigneeName?: string
  responsibleId?: string
  responsibleName?: string
  authorId: string
  authorName?: string
  startDate?: string
  dueDate?: string
  durationDays?: number
  estimatedHours?: number
  loggedHours?: number
  percentDone: number
  versionId?: number
  categoryId?: number
  customValues: CustomValue[]
  watchers: string[]
  journals?: WpJournal[]
  createdAt: string
  updatedAt: string
}

export interface ProjectStatusDef {
  id: number
  name: string
  color: string
}

export interface ProjectLifecyclePhase {
  id: number
  name: string
}

export interface ProjectMember {
  userId: string
  displayName: string
  roleName: string
}

export interface Project {
  id: number
  parentId?: number
  identifier: string
  name: string
  description?: string
  statusId?: number
  startDate?: string
  dueDate?: string
  isTemplate: boolean
  lifecyclePhaseId?: number
  clientName?: string
  enabledModules?: string[]
  members?: ProjectMember[]
  createdAt: string
  favorited?: boolean
  isActive?: boolean
  archivedAt?: string
}

export interface TimeEntry {
  id: number
  workPackageId: number
  projectId: number
  userId: string
  userDisplayName?: string
  spentOn: string
  hours: number
  activityId?: number
  comment?: string
  createdAt: string
}

export interface WikiPage {
  id: number
  projectId: number
  title: string
  content: string
  version: number
  authorId?: string
  updatedAt: string
}

export interface AiAgentDef {
  name: string
  displayName: string
  description: string
}

export interface AiAgentRun {
  id: number
  agentName: string
  inputSummary?: string
  outputSummary?: string
  status: 'Pending' | 'Confirmed' | 'Rejected'
  succeeded: boolean
  createdAt: string
}

// 查询参数
export interface WorkPackageQuery {
  projectId?: number
  typeId?: number
  statusId?: number
  assigneeId?: string
  parentId?: number
  versionId?: number
  search?: string
}
