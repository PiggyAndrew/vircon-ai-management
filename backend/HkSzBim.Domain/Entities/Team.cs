using HkSzBim.Domain.Enums;

namespace HkSzBim.Domain.Entities;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TeamKind Kind { get; set; }
    public int? PairTeamId { get; set; }
}
