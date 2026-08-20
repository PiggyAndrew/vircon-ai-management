# 任务书 · Agent C：资料入库 + 齐备度门禁

## 目标
实现资料上传（存 MinIO）、资料元数据管理、齐备度计算，并给"齐备度 <95% 禁派单"提供数据支撑。

## 必读（先读再动手）
- `tasks/00-统一契约.md`（Document 实体/路由/响应格式）
- `AGENTS.md`（铁律）
- 依赖 Agent A 的实体与 DbContext

## 你的范围
1. **MinIO 接入**：Infrastructure 新增 `MinioStorage`，实现统一文件存储接口 `IStorageService`（UploadAsync/GetUrlAsync/DeleteAsync）。MinIO 连接配置（Endpoint/AccessKey/SecretKey/Bucket）从 `appsettings.json` 读。用现成 `Minio` NuGet 包。
2. **资料接口**：
   - `POST /api/documents/upload`：multipart 上传 → 存 MinIO → 写 Document 元数据（自动按扩展名推断 DocType：dwg→建筑/结构/机电需人工标注，pdf/doc→规范，其余→其他；FileName 规范化）。
   - `GET /api/documents?projectId=`：项目资料列表（含状态）。
   - `GET /api/documents/readiness/{projectId}`：**齐备度计算**。
3. **齐备度规则**：按契约 DocType 五个类别，定义"应有资料模板"（每类至少 1 份），齐备度 = 已收 DocType 数 ÷ 应有 DocType 数 × 100%。返回结构：`{ projectId, readiness: <0-100>, items: [{ docType, status }], gatePassed: <bool≥95> }`。
4. **门禁联动**：提供 `GateService.CanDispatch(projectId)`（readiness ≥95），供 Agent D 派单时调用（D 调你暴露的 API 或共享服务，走契约）。

## 技术要点
- 存储用 MinIO 现成包；文件内容不进数据库，库只存 `StorageKey` 与元数据。
- 文件名规范化：`{ProjectCode}/{DocType}_{yyyyMMdd_HHmmss}_{原文件名}`，防重名、可追溯。
- 校验：文件大小上限 200MB、扩展名白名单（dwg/pdf/doc/docx/xlsx/jpg/png）。

## 边界（明确不做）
- 不做 OCR / AI 自动分类（属慢轨）。
- 不做 RPA 抓邮箱（Agent E 或后续，本期 H 只做手动上传 + 接口）。
- 不做前端上传页（Agent F 会调你的 API，你只保证接口）。

## 验收标准
- [ ] `dotnet build` 零错误。
- [ ] 上传文件 → MinIO 有对象、数据库有元数据、文件名符合规范。
- [ ] `readiness` 接口：缺类别时返回正确百分比；补齐后 ≥95 且 gatePassed=true。
- [ ] 超白名单/超大文件被拒并返回契约错误体。

## 交付物
- IStorageService + Minio 实现、DocumentController、ReadinessService、GateService
- appsettings.json 的 MinIO 段
- 交付说明：上传/齐备度接口的 curl 或 Postman 验证记录、MinIO 控制台对象截图