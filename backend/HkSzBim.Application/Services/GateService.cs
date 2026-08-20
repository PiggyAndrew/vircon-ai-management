using HkSzBim.Application.Interfaces;

namespace HkSzBim.Application.Services;

public class GateService : IGateService
{
    private readonly IReadinessService _readiness;

    public GateService(IReadinessService readiness)
    {
        _readiness = readiness;
    }

    public async Task<bool> CanDispatchAsync(int projectId, CancellationToken ct = default)
    {
        var readiness = await _readiness.GetReadinessAsync(projectId, ct);
        return readiness.GatePassed;
    }

    public async Task<int> GetReadinessAsync(int projectId, CancellationToken ct = default)
    {
        var readiness = await _readiness.GetReadinessAsync(projectId, ct);
        return readiness.Readiness;
    }
}