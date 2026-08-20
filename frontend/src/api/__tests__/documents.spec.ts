import { describe, it, expect, vi } from 'vitest'
import { isAllowedDocFile } from '../documents'
import { mockDocuments, mockReadiness, mockUploadDocument } from '../mock'

describe('isAllowedDocFile 上传白名单', () => {
  it('白名单扩展名全部放行', () => {
    for (const ext of ['dwg', 'pdf', 'doc', 'docx', 'xlsx', 'jpg', 'png']) {
      expect(isAllowedDocFile(`图纸.${ext}`)).toBe(true)
    }
  })

  it('大写扩展名忽略大小写放行', () => {
    expect(isAllowedDocFile('PLAN.DWG')).toBe(true)
  })

  it('非白名单扩展名拒绝', () => {
    expect(isAllowedDocFile('virus.exe')).toBe(false)
  })

  it('无扩展名拒绝', () => {
    expect(isAllowedDocFile('README')).toBe(false)
  })

  it('双后缀取最后一段判断', () => {
    expect(isAllowedDocFile('a.dwg.pdf')).toBe(true)
    expect(isAllowedDocFile('a.pdf.exe')).toBe(false)
  })
})

describe('mockReadiness 齐备度', () => {
  it('每个项目返回 5 个资料类型条目', async () => {
    const data = await mockReadiness(1)
    expect(data.items.length).toBe(5)
    for (const item of data.items) {
      expect(['已收', '缺失', '待确认']).toContain(item.statusName)
    }
  })

  it('readiness 在 0-100 且门槛判定一致', async () => {
    for (const projectId of [1, 2, 3]) {
      const data = await mockReadiness(projectId)
      expect(data.readiness).toBeGreaterThanOrEqual(0)
      expect(data.readiness).toBeLessThanOrEqual(100)
      expect(data.gatePassed).toBe(data.readiness >= 95)
    }
  })

  it('种子口径：DEMO-001 满额达标、DEMO-002 未达标', async () => {
    expect((await mockReadiness(1)).readiness).toBe(100)
    expect((await mockReadiness(1)).gatePassed).toBe(true)
    expect((await mockReadiness(2)).readiness).toBe(80)
    expect((await mockReadiness(2)).gatePassed).toBe(false)
  })
})

describe('mockDocuments', () => {
  it('按项目过滤', async () => {
    const rows1 = await mockDocuments(1)
    expect(rows1.length).toBe(4)
    const rows3 = await mockDocuments(3)
    expect(rows3.length).toBe(2)
    for (const d of rows3) expect(d.projectId).toBe(3)
  })
})

describe('mockUploadDocument 上传闭环', () => {
  it('白名单外文件被拒绝', async () => {
    const file = new File(['x'], 'bad.exe')
    await expect(mockUploadDocument({ projectId: 1, file })).rejects.toThrow('不支持的文件类型')
  })

  it('上传缺失类型后：行数增加、状态已收、齐备度上升、进度回调走满', async () => {
    const before = (await mockDocuments(2)).length
    const readinessBefore = (await mockReadiness(2)).readiness
    const onUploadProgress = vi.fn()
    const file = new File(['fake-dwg'], '机电大样.dwg')

    const row = await mockUploadDocument({ projectId: 2, file, docType: 4, onUploadProgress })

    expect(row.docStatusName).toBe('已收')
    expect(row.fileName).toBe('机电大样.dwg')
    expect((await mockDocuments(2)).length).toBe(before + 1)
    expect((await mockReadiness(2)).readiness).toBeGreaterThan(readinessBefore)
    expect((await mockReadiness(2)).gatePassed).toBe(true)
    expect(onUploadProgress).toHaveBeenLastCalledWith(100)
  })
})
