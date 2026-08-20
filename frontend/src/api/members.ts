import http from './http'
import { mockMembers } from './mock'

// 后端暂无用户列表接口（契约 §6 未定义 GET /api/users），指派执行人下拉走 mock；
// 接口就绪后删除本常量与 || 分支即可切真实。
const MEMBERS_API_PENDING = true

const useMock = import.meta.env.VITE_USE_MOCK === 'true' || MEMBERS_API_PENDING

export interface MemberDto {
  userId: string
  displayName: string
  role: string
  teamId: number | null
}

export async function getMembers(role?: string): Promise<MemberDto[]> {
  if (useMock) return mockMembers(role)
  return http.get('/users', { params: role ? { role } : undefined }) as Promise<MemberDto[]>
}
