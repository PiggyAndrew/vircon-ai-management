namespace HkSzBim.Application.Common;

public class LarkSettings
{
    public string AppId { get; set; } = string.Empty;
    public string AppSecret { get; set; } = string.Empty;
    public bool Mock { get; set; } = true;
    public string ReadToken { get; set; } = "mock-lark-token";
    public string BaseUrl { get; set; } = "https://open.feishu.cn/open-apis";
    public string AppToken { get; set; } = string.Empty;
    public string OrderTableId { get; set; } = string.Empty;
    public string PaymentTableId { get; set; } = string.Empty;
}