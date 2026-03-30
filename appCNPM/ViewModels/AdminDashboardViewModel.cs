using GymManagementMvc.Models;

namespace GymManagementMvc.ViewModels;

public class AdminDashboardViewModel
{
    public List<DashboardSummaryViewModel> SummaryCards { get; set; } = [];
    public List<Member> Members { get; set; } = [];
    public List<Trainer> Trainers { get; set; } = [];
    public List<Equipment> Equipment { get; set; } = [];
}
