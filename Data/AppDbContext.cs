using Microsoft.EntityFrameworkCore;

namespace MyDashboardApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ClockInRecord> ClockInRecords { get; set; }
        public DbSet<LeaveRecord> LeaveRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 索引設定
            modelBuilder.Entity<ClockInRecord>()
                .HasIndex(c => c.EmployeeNo);

            modelBuilder.Entity<ClockInRecord>()
                .HasIndex(c => c.ClockInDateTime);

            modelBuilder.Entity<LeaveRecord>()
                .HasIndex(l => l.FormNo)
                .IsUnique();

            modelBuilder.Entity<LeaveRecord>()
                .HasIndex(l => l.EmployeeNo);

            modelBuilder.Entity<LeaveRecord>()
                .HasIndex(l => l.Status);

            // 示範資料 (只保留張三的資料)
            modelBuilder.Entity<LeaveRecord>().HasData(
                new LeaveRecord
                {
                    Id = new Guid("6A5F8B7C-A454-46AB-B94E-2A1ABFD3D4A0"),
                    FormNo = "L001",
                    EmployeeNo = "E001",
                    EmployeeName = "張三",
                    Department = "資訊部",
                    LeaveType = "病假",
                    StartDate = new DateTime(2024, 10, 31),
                    EndDate = new DateTime(2024, 11, 1),
                    LeaveDays = 1,
                    Reason = "感冒就醫",
                    Status = "已核准",
                    CreatedDate = new DateTime(2024, 10, 29)
                }
            );
        }
    }
}
