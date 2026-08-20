import http from './http'
import { mockOrders, mockSyncOrders } from './mock'

const useMock = import.meta.env.VITE_USE_MOCK === 'true'

export interface OrderDto {
  id: number
  orderCode: string
  projectCode: string
  projectName: string
  phaseName: string
  amount: number
  paymentStatus: string
  dueDate: string | null
  syncedAt: string
}

export interface OrderSyncResult {
  inserted: number
  updated: number
  unmatched: number
  syncedAt: string
  mock: boolean
}

export async function getOrders(projectCode?: string): Promise<OrderDto[]> {
  if (useMock) return mockOrders(projectCode)
  return http.get('/orders', { params: { projectCode } }) as Promise<OrderDto[]>
}

export async function syncOrders(): Promise<OrderSyncResult> {
  if (useMock) return mockSyncOrders()
  return http.post('/orders/sync') as Promise<OrderSyncResult>
}