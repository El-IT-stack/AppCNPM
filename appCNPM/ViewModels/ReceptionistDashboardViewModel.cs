using GymManagementMvc.Models;

namespace GymManagementMvc.ViewModels;

public class ReceptionistDashboardViewModel
{
    public List<DashboardSummaryViewModel> SummaryCards { get; set; } = [];
    public List<Member> RecentMembers { get; set; } = [];
    public List<Invoice> RecentInvoices { get; set; } = [];
}
