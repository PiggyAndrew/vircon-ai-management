using HkSzBim.Application.DTOs;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.Services;

public static class ReadinessCalculator
{
    public static ProjectReadinessDto Calculate(int projectId, IEnumerable<DocType> receivedDocTypes)
    {
        var received = receivedDocTypes.Distinct().ToHashSet();
        var required = DocReadinessTemplate.RequiredDocTypes;

        var items = required.Select(t =>
        {
            var ok = received.Contains(t);
            return new ReadinessItemDto
            {
                DocType = (int)t,
                DocTypeName = t.ToString(),
                Status = ok ? (int)DocStatus.已收 : (int)DocStatus.缺失,
                StatusName = ok ? DocStatus.已收.ToString() : DocStatus.缺失.ToString()
            };
        }).ToList();

        var receivedCount = required.Count(t => received.Contains(t));
        var readiness = required.Length == 0 ? 0 : (int)Math.Round(receivedCount * 100.0 / required.Length);
        var gatePassed = readiness >= DocReadinessTemplate.GateThreshold;

        return new ProjectReadinessDto
        {
            ProjectId = projectId,
            Readiness = readiness,
            Items = items,
            GatePassed = gatePassed
        };
    }
}