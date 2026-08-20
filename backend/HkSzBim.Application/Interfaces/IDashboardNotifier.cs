using HkSzBim.Application.DTOs;

namespace HkSzBim.Application.Interfaces;

public interface IDashboardNotifier
{
    Task NotifyDashboardUpdatedAsync(DashboardUpdatePayload payload);
}