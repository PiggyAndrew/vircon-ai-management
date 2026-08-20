import http from './http'
import { mockDocuments, mockReadiness, mockUploadDocument } from './mock'

const useMock = import.meta.env.VITE_USE_MOCK === 'true'

/** 后端上传白名单：dwg/pdf/doc/docx/xlsx/jpg/png，上限 200MB */
export const ALLOWED_DOC_EXTENSIONS: readonly string[] = ['dwg', 'pdf', 'doc', 'docx', 'xlsx', 'jpg', 'png']
export const MAX_DOC_SIZE = 200 * 1024 * 1024

/** 取最后一个 '.' 后缀小写比对；无扩展名视为非法 */
export function isAllowedDocFile(fileName: string): boolean {
  const idx = fileName.lastIndexOf('.')
  if (idx < 0) return false
  return ALLOWED_DOC_EXTENSIONS.includes(fileName.slice(idx + 1).toLowerCase())
}

export interface DocumentDto {
  id: number
  projectId: number
  fileName: string
  /** 0=建筑图 1=结构图 2=机电图 3=规范 4=其他 */
  docType: number
  docTypeName: string
  storageKey: string | null
  /** 0=已收 1=缺失 2=待确认 */
  docStatus: number
  docStatusName: string
  uploadedBy: string | null
  uploadedAt: string
  /** MinIO 预签名地址（后端返回时有） */
  url: string | null
}

export interface ReadinessItem {
  docType: number
  docTypeName: string
  status: number
  statusName: string
}

export interface ProjectReadiness {
  projectId: number
  /** 0-100 百分比 */
  readiness: number
  items: ReadinessItem[]
  /** readiness >= 95 时 true（派单门槛） */
  gatePassed: boolean
}

export async function getDocuments(projectId: number): Promise<DocumentDto[]> {
  if (useMock) return mockDocuments(projectId)
  return http.get('/documents', { params: { projectId } }) as Promise<DocumentDto[]>
}

export async function getReadiness(projectId: number): Promise<ProjectReadiness> {
  if (useMock) return mockReadiness(projectId)
  return http.get(`/documents/readiness/${projectId}`) as Promise<ProjectReadiness>
}

export interface UploadDocumentParams {
  projectId: number
  file: File
  docType?: number
  onUploadProgress?: (percent: number) => void
}

export async function uploadDocument(params: UploadDocumentParams): Promise<DocumentDto> {
  if (useMock) return mockUploadDocument(params)
  const formData = new FormData()
  formData.append('projectId', String(params.projectId))
  if (params.docType !== undefined) formData.append('docType', String(params.docType))
  formData.append('file', params.file)
  // 注意：不手动设 Content-Type（axios+FormData 自动带 boundary）；timeout 覆盖默认 15s（大文件）
  return http.post('/documents/upload', formData, {
    timeout: 300000,
    onUploadProgress: (e) => {
      params.onUploadProgress?.(Math.round((e.loaded / (e.total || 1)) * 100))
    }
  }) as Promise<DocumentDto>
}
