# 交付说明 · Agent1 · P1 后端收尾

- 分支：`feature/agent1-p1-backend`（独立 worktree，未合并 master，待主协调集成）
- 日期：2026-08-20
- 任务书：`tasks/08-P1后端收尾-Agent1.md`

## 一、改动清单

### 新增文件
| 文件 | 说明 |
|---|---|
| `backend/HkSzBim.Application/DTOs/ProjectDtos.cs` | 项目 DTO（ProjectDto/CreateProjectRequest/UpdateProjectRequest/ProjectListQuery/ProjectTaskCounts） |
| `backend/HkSzBim.Application/DTOs/ResourceMetricsDtos.cs` | 资源仪表盘 DTO（输入/输出/7 指标定义） |
| `backend/HkSzBim.Application/Interfaces/IProjectContracts.cs` | IProjectService |
| `backend/HkSzBim.Application/Interfaces/IResourceContracts.cs` | IResourceMetricsService |
| `backend/HkSzBim.Application/Services/ProjectService.cs` | 项目业务（必填/日期/Code 唯一校验、日期 UTC 规范化） |
| `backend/HkSzBim.Application/Services/ResourceMetricsCalculator.cs` | 资源 7 指标纯计算器（可单测） |
| `backend/HkSzBim.Infrastructure/Services/ResourceMetricsService.cs` | EF 聚合（Users/Teams/Tasks/Roles → 计算器） |
| `backend/HkSzBim.Api/Controllers/ProjectsController.cs` | `api/projects` 路由 |
| `backend/HkSzBim.Api/Controllers/ResourcesController.cs` | `api/resources/metrics` 路由（限 CompanyAdmin/HkManager） |
| `backend/HkSzBim.Tests/ProjectServiceTests.cs` | 项目业务规则测试 ×9 |
| `backend/HkSzBim.Tests/ResourceMetricsCalculatorTests.cs` | 资源指标计算测试 ×4 |

### 修改文件
| 文件 | 说明 |
|---|---|
| `tasks/00-统一契约.md` | §6 项目/资源路由补充 query 参数（契约先行，已登记） |
| `港深BIM-分阶段实施方案.md` | 变更记录表登记一行 |
| `backend/HkSzBim.Application/Interfaces/IDocumentContracts.cs` | IProjectRepository 追加 Query/GetTaskCounts/Add/Update |
| `backend/HkSzBim.Infrastructure/Repositories/ProjectRepository.cs` | 实现上述方法（teamId=经任务执行人所属团队子查询筛选） |
| `backend/HkSzBim.Api/Extensions/BusinessServicesExtensions.cs` | 注册 `IProjectService`（**主协调合并点 1**） |
| `backend/HkSzBim.Infrastructure/DependencyInjection.cs` | 注册 `IResourceMetricsService`（**主协调合并点 2**） |
| `backend/HkSzBim.Infrastructure/Services/TimesheetService.cs` | **存量缺陷修复**：报工日期无时区标记（如 `2026-08-20`）写入 postgres timestamptz 抛 500，规范化为 UTC（**主协调合并点 3**） |

**未改**：`Program.cs`（铁律）、`docker-compose.yml`、`appsettings.json`、任何实体/枚举。

## 二、契约变更登记

| 变更 | 内容 |
|---|---|
| 项目路由 | `GET /api/projects?status=<ProjectStatus>&teamId=`——status 按枚举（中文名或数字均可）；**teamId 语义=该团队成员（任务执行人 AppUser.TeamId）有承接任务的项目**，不新增 Project.TeamId 实体字段 |
| 资源路由 | `GET /api/resources/metrics?teamId=` 可选筛选 |

## 三、新增接口说明与 curl 示例

环境：`BASE=http://localhost:5163`，登录 `TOKEN=$(curl -s -X POST $BASE/api/auth/login -H 'Content-Type: application/json' -d '{"username":"admin","password":"Passw0rd!"}' | sed -n 's/.*"token":"\([^"]*\)".*/\1/p')`

### 项目 CRUD（POST/PUT 限 CompanyAdmin/HkManager；GET 登录即可）

```bash
# 创建（Code 唯一=飞书订单关联键；日期无时区按 UTC）
curl -X POST $BASE/api/projects -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' -d \
  '{"code":"PRJ-E2E-001","name":"端到端验证项目","clientName":"验证甲方","status":0,"startDate":"2026-08-01","endDate":"2026-12-31","boundaryJson":"{\"must\":[\"建筑图\"]}"}'
# → 200 {"id":2,"code":"PRJ-E2E-001",...,"statusName":"准备","taskCount":0,"openTaskCount":0}
# 重复 Code → 409 {"error":{"code":409,"message":"项目编号 PRJ-E2E-001 已存在…"}}
# 开始>结束 → 400 {"error":{"code":400,"message":"开始日期不能晚于结束日期"}}

# 列表 + 筛选（status 支持中文枚举名或数字；teamId=2 筛"深圳团队有承接任务"的项目）
curl "$BASE/api/projects?status=准备" -H "Authorization: Bearer $TOKEN"
curl "$BASE/api/projects?teamId=2" -H "Authorization: Bearer $TOKEN"

# 单查 / 更新（字段全可选，改码时校验唯一）
curl $BASE/api/projects/2 -H "Authorization: Bearer $TOKEN"
curl -X PUT $BASE/api/projects/2 -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' -d '{"name":"端到端验证项目V2","status":1}'
```

### 资源仪表盘（限 CompanyAdmin/HkManager）

```bash
curl $BASE/api/resources/metrics -H "Authorization: Bearer $TOKEN"
curl "$BASE/api/resources/metrics?teamId=2" -H "Authorization: Bearer $TOKEN"
```

返回结构：`generatedAt` + `teams[]`（团队汇总）+ `members[]`（每人 7 指标）。
**7 指标**：activeTaskCount(在手任务数)、assignedHours(在手标准工时=负荷)、totalTaskCount、overdueCount、completedCount、completionRate(0-1)、skillMatchRate。其中 **skillMatchRate 恒为 null**——P1 契约 TaskItem 无技能要求字段，P2 派单技能匹配接入后填充（DTO 有注释）。逾期口径与 `TaskItem.IsOverdue` 一致（SLA 已过且未 Done）。

## 四、MinIO 联调结果（端到端全通）

**本机环境说明**：端口 9000 被 opencode 工具的本地 minio.exe 占用、5432/5162 为主仓库实例占用。为不动共享配置，MinIO 以同镜像同卷起备用端口容器（`docker run -d --name hk_sz_bim_minio_alt -p 9002:9000 -p 9003:9001 … minio/minio`），API 用环境变量 `MinIO__Endpoint=localhost:9002` + `ASPNETCORE_URLS=http://localhost:5163 dotnet run --no-launch-profile` 启动。**docker-compose.yml 未改**；其他机器按 compose 标准端口 9000 直接可用。

| 环节 | 结果 |
|---|---|
| POST /api/documents/upload ×5（docType=0..4） | ✅ 5 个对象入库，storageKey=`{项目Code}/{类型}_{时间戳}_{文件名}` |
| MinIO 桶对象 | ✅ `mc ls` 见 5 对象于 `hk-sz-bim` 桶 |
| DB 元数据 | ✅ Documents 表 5 行，StorageKey 与对象一致 |
| 齐备度联动 | ✅ 上传前 readiness=0 → 上传 5 类后 =100、gatePassed=true |
| 派单门禁 | ✅ readiness<95% 创建任务 409"禁止派单"；达标后创建成功且 readinessAtCreation=100 |
| 预签名 URL | ✅ list 返回 url → GET 下载内容与原文件逐字节一致（1h 有效期） |
| 删除 | ✅ `mc rm` 删除对象成功（MinioStorage.DeleteAsync 已实现；资料模块暂无删除 API，属后续文件替换功能） |

## 五、全接口验收记录（种子账号，2026-08-20）

| 模块 | 接口 | 结果 |
|---|---|---|
| 认证 | login / me / register(Admin) / 非Admin注册403 / 无Token401 | ✅ 全过 |
| 项目(新) | 列表/筛选(status中文+数字、teamId)/单查/404/创建/409重复/400日期/更新 | ✅ 全过 |
| 资料 | upload×5 / list(含URL) / readiness 0→100 | ✅ 全过（见上表） |
| 任务 | 门禁409 / 创建(gateOk+readinessAtCreation) / 派单sz1 / Todo→InProgress→Review→Done / 非法流转400 | ✅ 全过 |
| 工时 | sz1报工 / 列表 / 飞书只读(对/错令牌 200/401) | ✅ 修复存量日期缺陷后全过 |
| 订单 | sync(mock,inserted=4) / list?projectCode= | ✅ 全过 |
| 看板 | dashboard/overview（summary+矩阵 2项目×2团队） | ✅ |
| 月报 | reports/monthly（actualHours=6 与报工一致，byTeam 聚合） | ✅ |
| 资源(新) | metrics 全量/teamId 筛/SzMember 403；sz1 指标随任务实时变化（total=2 done=2 rate=1） | ✅ 全过 |

## 六、构建与测试（交付前统一命令）

```
dotnet build backend/HkSzBim.Api  → 已成功生成，0 警告 0 错误
dotnet test backend/HkSzBim.Tests → 已通过! 失败:0 通过:74 总计:74（上轮 61 + 新增 13）
```

新增测试覆盖：项目 Code 唯一(创建409/改码冲突409/保留自身不冲突)、必填400、日期倒挂400、无时区日期规范化UTC、列表统计透传；资源指标（多任务七指标、无任务全零、Done 不计逾期、团队汇总聚合）。

## 七、给主协调的集成注意点

1. **合并点**：`BusinessServicesExtensions.cs`(+1 行 IProjectService)、`Infrastructure/DependencyInjection.cs`(+1 行 IResourceMetricsService)、`TimesheetService.cs`(日期修复)——Program.cs 无需任何改动。
2. **契约**：00-统一契约.md §6 两行 query 参数补充 + 总控变更记录表已登记，无需再走流程。
3. **测试环境**：`hk_sz_bim_minio_alt` 容器（9002/9003）仍在运行供复验，验收后可 `docker rm -f hk_sz_bim_minio_alt`；共享 pg(5432) 中留有 E2E 数据：项目 `PRJ-E2E-001`(id=2)、Documents id6-10、任务 id=2、工时 id=1、用户 sz_e2e——如需清场可删。
4. **前端对接**：项目管理页用 `/api/projects?status=&teamId=`（teamId 下拉数据可从 dashboard overview matrix rows 取）；资源页直接消费 metrics 的 teams/members。
