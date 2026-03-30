namespace GymManagementMvc.Models;

public class Member
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string MembershipPlan { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public MembershipStatus Status { get; set; }
    public string AssignedTrainer { get; set; } = string.Empty;
    public decimal WeightKg { get; set; }
    public decimal BodyFatPercent { get; set; }
    public int SessionsThisMonth { get; set; }
}
