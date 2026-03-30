using GymManagementMvc.Models;

namespace GymManagementMvc.ViewModels;

public class MemberDashboardViewModel
{
    public string MemberName { get; set; } = string.Empty;
    public string MembershipPlan { get; set; } = string.Empty;
    public DateTime NextSession { get; set; }
    public List<DashboardSummaryViewModel> SummaryCards { get; set; } = [];
    public List<WorkoutSession> Sessions { get; set; } = [];
}
