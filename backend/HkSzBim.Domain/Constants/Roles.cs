namespace HkSzBim.Domain.Constants;

public static class Roles
{
    public const string CompanyAdmin = "CompanyAdmin";
    public const string HkManager = "HkManager";
    public const string SzMember = "SzMember";
    public const string ClientViewer = "ClientViewer";

    public static readonly string[] All = { CompanyAdmin, HkManager, SzMember, ClientViewer };
}
