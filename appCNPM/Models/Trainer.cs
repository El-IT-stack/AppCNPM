namespace GymManagementMvc.Models;

public class Trainer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int ActiveStudents { get; set; }
    public decimal Rating { get; set; }
}
