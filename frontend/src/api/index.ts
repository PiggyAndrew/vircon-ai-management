// 阶段 A 前端统一 API 服务层
// 当前全部走 mock（共享响应式数据，驱动各视图联动）。
// 后端就绪后：仅需把每个模块内部改为调用真实 HTTP，签名不变，页面无需改动。

import * as wpApi from './mock/actions'
import * as projApi from './mock/projects'
import * as settingsModule from './mock/settings'
import * as adminModule from './mock/admin'
import * as permModule from './mock/permissions'

export const workPackageApi = wpApi
export const projectApi = projApi
export const settingsApi = settingsModule
export const adminApi = adminModule
export const permissionApi = permModule
