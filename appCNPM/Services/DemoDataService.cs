using GymManagementMvc.Models;
using GymManagementMvc.ViewModels;

namespace GymManagementMvc.Services;

public class DemoDataService
{
    private readonly List<Member> _members =
    [
        new Member { Id = 1, Code = "MB001", FullName = "Nguyễn Minh Anh", Phone = "0901234567", MembershipPlan = "Premium 12 tháng", ExpiryDate = DateTime.Today.AddMonths(10), Status = MembershipStatus.Active, AssignedTrainer = "Lê Tuấn Kiệt", WeightKg = 71.5m, BodyFatPercent = 18.2m, SessionsThisMonth = 16 },
        new Member { Id = 2, Code = "MB002", FullName = "Trần Bảo Ngọc", Phone = "0912345678", MembershipPlan = "PT 3 buổi/tuần", ExpiryDate = DateTime.Today.AddDays(5), Status = MembershipStatus.Pending, AssignedTrainer = "Phạm Quốc Huy", WeightKg = 55.2m, BodyFatPercent = 23.4m, SessionsThisMonth = 11 },
        new Member { Id = 3, Code = "MB003", FullName = "Lê Quốc Duy", Phone = "0987654321", MembershipPlan = "Basic 6 tháng", ExpiryDate = DateTime.Today.AddDays(-2), Status = MembershipStatus.Expired, AssignedTrainer = "Lê Tuấn Kiệt", WeightKg = 82.0m, BodyFatPercent = 24.1m, SessionsThisMonth = 6 },
        new Member { Id = 4, Code = "MB004", FullName = "Phan Thu Hà", Phone = "0933444555", MembershipPlan = "Yoga & Cardio", ExpiryDate = DateTime.Today.AddMonths(3), Status = MembershipStatus.Active, AssignedTrainer = "Phạm Quốc Huy", WeightKg = 49.4m, BodyFatPercent = 21.0m, SessionsThisMonth = 14 }
    ];

    private readonly List<Trainer> _trainers =
    [
        new Trainer { Id = 1, FullName = "Lê Tuấn Kiệt", Specialty = "Strength & Conditioning", ActiveStudents = 12, Rating = 4.9m },
        new Trainer { Id = 2, FullName = "Phạm Quốc Huy", Specialty = "Fat Loss & Mobility", ActiveStudents = 9, Rating = 4.8m },
        new Trainer { Id = 3, FullName = "Đỗ Hải Yến", Specialty = "Yoga & Recovery", ActiveStudents = 15, Rating = 4.9m }
    ];

    private readonly List<Invoice> _invoices =
    [
        new Invoice { Id = 1, InvoiceCode = "INV-1001", MemberName = "Nguyễn Minh Anh", ServiceName = "Gia hạn Premium", Amount = 8500000, PaymentMethod = "Chuyển khoản", CreatedAt = DateTime.Today.AddDays(-1) },
        new Invoice { Id = 2, InvoiceCode = "INV-1002", MemberName = "Trần Bảo Ngọc", ServiceName = "Gói PT tháng", Amount = 4200000, PaymentMethod = "Tiền mặt", CreatedAt = DateTime.Today.AddDays(-1) },
        new Invoice { Id = 3, InvoiceCode = "INV-1003", MemberName = "Phan Thu Hà", ServiceName = "Lớp Yoga", Amount = 1800000, PaymentMethod = "Momo", CreatedAt = DateTime.Today }
    ];

    private readonly List<Equipment> _equipment =
    [
        new Equipment { Id = 1, Name = "Treadmill X9", Area = "Cardio Zone", Status = "Active", LastMaintenance = DateTime.Today.AddDays(-12) },
        new Equipment { Id = 2, Name = "Smith Machine Pro", Area = "Strength Zone", Status = "Maintenance", LastMaintenance = DateTime.Today.AddDays(-2) },
        new Equipment { Id = 3, Name = "Air Bike", Area = "Functional Area", Status = "Active", LastMaintenance = DateTime.Today.AddDays(-20) }
    ];

    private readonly List<WorkoutSession> _sessions =
    [
        new WorkoutSession { Id = 1, MemberName = "Nguyễn Minh Anh", TrainerName = "Lê Tuấn Kiệt", StartTime = DateTime.Today.AddHours(8), SessionType = "Push Day", Status = "Confirmed" },
        new WorkoutSession { Id = 2, MemberName = "Trần Bảo Ngọc", TrainerName = "Phạm Quốc Huy", StartTime = DateTime.Today.AddHours(10), SessionType = "Fat Loss", Status = "Pending" },
        new WorkoutSession { Id = 3, MemberName = "Phan Thu Hà", TrainerName = "Đỗ Hải Yến", StartTime = DateTime.Today.AddHours(17), SessionType = "Yoga Flow", Status = "Confirmed" },
        new WorkoutSession { Id = 4, MemberName = "Lê Quốc Duy", TrainerName = "Lê Tuấn Kiệt", StartTime = DateTime.Today.AddDays(1).AddHours(18), SessionType = "Leg Day", Status = "Rescheduled" }
    ];

    public List<Member> GetMembers(string? keyword = null)
    {
        var query = _members.AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim().ToLower();
            query = query.Where(x =>
                x.FullName.ToLower().Contains(keyword) ||
                x.Code.ToLower().Contains(keyword) ||
                x.Phone.Contains(keyword));
        }

        return query.OrderBy(x => x.FullName).ToList();
    }

    public List<Invoice> GetInvoices() => _invoices.OrderByDescending(x => x.CreatedAt).ToList();
    public List<Trainer> GetTrainers() => _trainers.OrderBy(x => x.FullName).ToList();
    public List<Equipment> GetEquipment() => _equipment.OrderBy(x => x.Name).ToList();
    public List<WorkoutSession> GetSessions() => _sessions.OrderBy(x => x.StartTime).ToList();

    public MemberDashboardViewModel GetMemberDashboard()
    {
        return new MemberDashboardViewModel
        {
            MemberName = "Nguyễn Minh Anh",
            MembershipPlan = "Premium 12 tháng",
            NextSession = DateTime.Today.AddDays(1).AddHours(18),
            SummaryCards =
            [
                new DashboardSummaryViewModel { Title = "Buổi tập tháng này", Value = "16", Delta = "+4 so với tháng trước", Icon = "fitness_center" },
                new DashboardSummaryViewModel { Title = "Cân nặng", Value = "71.5 kg", Delta = "-1.2 kg", Icon = "monitor_weight" },
                new DashboardSummaryViewModel { Title = "Body Fat", Value = "18.2%", Delta = "-0.8%", Icon = "query_stats" },
                new DashboardSummaryViewModel { Title = "PT phụ trách", Value = "Lê Tuấn Kiệt", Delta = "Lịch gần nhất đã xác nhận", Icon = "person" }
            ],
            Sessions = _sessions.Where(x => x.MemberName == "Nguyễn Minh Anh").OrderBy(x => x.StartTime).ToList()
        };
    }

    public ReceptionistDashboardViewModel GetReceptionistDashboard()
    {
        return new ReceptionistDashboardViewModel
        {
            SummaryCards =
            [
                new DashboardSummaryViewModel { Title = "Check-in hôm nay", Value = "128", Delta = "+12%", Icon = "login" },
                new DashboardSummaryViewModel { Title = "Hội viên mới", Value = "08", Delta = "Trong 24 giờ", Icon = "group_add" },
                new DashboardSummaryViewModel { Title = "Doanh thu quầy", Value = "14.5M", Delta = "Đã thu hôm nay", Icon = "payments" },
                new DashboardSummaryViewModel { Title = "Locker còn trống", Value = "21", Delta = "Tầng 1 và 2", Icon = "lock" }
            ],
            RecentMembers = GetMembers().Take(4).ToList(),
            RecentInvoices = GetInvoices().Take(3).ToList()
        };
    }

    public TrainerDashboardViewModel GetTrainerDashboard()
    {
        return new TrainerDashboardViewModel
        {
            TrainerName = "Lê Tuấn Kiệt",
            SummaryCards =
            [
                new DashboardSummaryViewModel { Title = "Học viên active", Value = "12", Delta = "2 học viên mới", Icon = "groups" },
                new DashboardSummaryViewModel { Title = "Buổi hôm nay", Value = "5", Delta = "3 đã xác nhận", Icon = "calendar_month" },
                new DashboardSummaryViewModel { Title = "Đánh giá", Value = "4.9/5", Delta = "Từ 126 phản hồi", Icon = "star" },
                new DashboardSummaryViewModel { Title = "Tỷ lệ hoàn thành", Value = "91%", Delta = "Giáo án tuần này", Icon = "task_alt" }
            ],
            Students = _members.Where(x => x.AssignedTrainer == "Lê Tuấn Kiệt").ToList(),
            TodaySessions = _sessions.Where(x => x.TrainerName == "Lê Tuấn Kiệt").OrderBy(x => x.StartTime).ToList()
        };
    }

    public AdminDashboardViewModel GetAdminDashboard()
    {
        return new AdminDashboardViewModel
        {
            SummaryCards =
            [
                new DashboardSummaryViewModel { Title = "Tổng hội viên", Value = _members.Count.ToString(), Delta = "3 active mới", Icon = "groups" },
                new DashboardSummaryViewModel { Title = "Huấn luyện viên", Value = _trainers.Count.ToString(), Delta = "1 cần đánh giá KPI", Icon = "badge" },
                new DashboardSummaryViewModel { Title = "Doanh thu tháng", Value = "245M", Delta = "+18% MoM", Icon = "bar_chart" },
                new DashboardSummaryViewModel { Title = "Thiết bị bảo trì", Value = _equipment.Count(x => x.Status == "Maintenance").ToString(), Delta = "Cần xử lý sớm", Icon = "build" }
            ],
            Members = GetMembers(),
            Trainers = GetTrainers(),
            Equipment = GetEquipment()
        };
    }

    public void AddMember(string fullName, string phone, string plan)
    {
        var newId = _members.Max(x => x.Id) + 1;
        _members.Add(new Member
        {
            Id = newId,
            Code = $"MB{newId:000}",
            FullName = fullName,
            Phone = phone,
            MembershipPlan = plan,
            ExpiryDate = DateTime.Today.AddMonths(1),
            Status = MembershipStatus.Pending,
            AssignedTrainer = "Chưa phân công",
            WeightKg = 0,
            BodyFatPercent = 0,
            SessionsThisMonth = 0
        });
    }
}
