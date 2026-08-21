// 前端统一 API 服务层（对接真实后端 HTTP API）
// 后端地址由 httpClient 配置（VITE_API_BASE 或默认 http://localhost:5100）

import * as wpApi from './http/workPackages'
import * as projApi from './http/projects'
import * as settingsModule from './http/settings'
import * as adminModule from './http/admin'
import * as permModule from './http/permissions'

export const workPackageApi = wpApi
export const projectApi = projApi
export const settingsApi = settingsModule
export const adminApi = adminModule
export const permissionApi = permModule