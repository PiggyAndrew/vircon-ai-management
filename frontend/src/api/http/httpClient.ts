import axios from 'axios'

// 后端 API 基地址（开发阶段：后端跑在 5100；生产可配 VITE_API_BASE）
const baseURL = import.meta.env.VITE_API_BASE || 'http://localhost:5162'

const client = axios.create({
  baseURL,
  timeout: 30000
})

// 请求拦截：附加 JWT
client.interceptors.request.use((config) => {
  const token = localStorage.getItem('hk_bim_token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

// 响应拦截：统一解析业务错误，直接返回 data
client.interceptors.response.use(
  (res) => res.data,
  (err) => {
    const status = err.response?.status
    // 401：token 无效/过期 → 清理本地登录态，跳转登录页（登录接口本身除外）
    if (status === 401 && !err.config?.url?.includes('/api/auth/login')) {
      localStorage.removeItem('hk_bim_token')
      localStorage.removeItem('hk_bim_user')
      if (window.location.pathname !== '/login') {
        window.location.href = '/login'
      }
    }
    const data = err.response?.data
    const message = data?.error?.message || data?.message || err.message || '请求失败'
    const error = new Error(message) as Error & { status?: number }
    error.status = status
    throw error
  }
)

// 类型安全的数据访问（拦截器已把 AxiosResponse 换成 data）
export const http = {
  get: (url: string, config?: any) => client.get(url, config) as Promise<any>,
  post: (url: string, body?: any, config?: any) => client.post(url, body, config) as Promise<any>,
  put: (url: string, body?: any, config?: any) => client.put(url, body, config) as Promise<any>,
  delete: (url: string, config?: any) => client.delete(url, config) as Promise<any>
}

export default http