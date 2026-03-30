namespace GymManagementMvc.Models;

public class WorkoutSession
{
    public int Id { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string TrainerName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public string SessionType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
