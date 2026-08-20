/**
 * 错误处理帮助：统一「真实接口由 http 拦截器弹错、mock 抛 Error 由页面弹」的双弹规避模式。
 * 页面 catch 统一写法：
 *   catch (err) { if (!hasHttpResponse(err)) ElMessage.error(errorMessage(err, 'xx失败')) }
 */
export function hasHttpResponse(err: unknown): boolean {
  return typeof err === 'object' && err !== null && 'response' in err
}

export function errorMessage(err: unknown, fallback = '操作失败，请稍后重试'): string {
  if (err instanceof Error && err.message) return err.message
  return fallback
}
