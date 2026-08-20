import { describe, it, expect } from 'vitest'
import { mockOverview } from '../mock'

describe('mockOverview', () => {
  it('返回总览与矩阵结构', async () => {
    const data = await mockOverview()
    expect(data.summary.totalTasks).toBeGreaterThan(0)
    expect(data.matrix.projects.length).toBeGreaterThan(0)
    expect(data.matrix.rows.length).toBeGreaterThan(0)
  })

  it('矩阵单元格包含任务数完成率与红黄绿评级', async () => {
    const data = await mockOverview()
    for (const row of data.matrix.rows) {
      expect(row.cells.length).toBe(data.matrix.projects.length)
      for (const cell of row.cells) {
        expect(['Green', 'Yellow', 'Red']).toContain(cell.rating)
        expect(cell.completionRate).toBeGreaterThanOrEqual(0)
        expect(cell.completionRate).toBeLessThanOrEqual(100)
      }
    }
  })

  it('红黄绿评级与任务完成率一致', async () => {
    const data = await mockOverview()
    for (const row of data.matrix.rows) {
      for (const cell of row.cells) {
        if (cell.rating === 'Green') {
          expect(cell.overdueCount).toBe(0)
          expect(cell.completionRate).toBeGreaterThanOrEqual(80)
        } else if (cell.rating === 'Red') {
          expect(cell.overdueCount > 2 || cell.completionRate < 50).toBe(true)
        }
      }
    }
  })
})