using GymManagementMvc.Models;

namespace GymManagementMvc.ViewModels;

public class TrainerDashboardViewModel
{
    public string TrainerName { get; set; } = string.Empty;
    public List<DashboardSummaryViewModel> SummaryCards { get; set; } = [];
    public List<Member> Students { get; set; } = [];
    public List<WorkoutSession> TodaySessions { get; set; } = [];
}
