using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Models.Entities;

namespace QuanLyNhanVien.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AttendanceDailySummary> AttendanceDailySummaries { get; set; }

    public virtual DbSet<AttendanceLog> AttendanceLogs { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmploymentContract> EmploymentContracts { get; set; }

    public virtual DbSet<KhenThuongKyLuat> KhenThuongKyLuats { get; set; }

    public virtual DbSet<LoaiKtkl> LoaiKtkls { get; set; }

    public virtual DbSet<OvertimeRecord> OvertimeRecords { get; set; }

    public virtual DbSet<Payroll> Payrolls { get; set; }

    public virtual DbSet<PayrollDisciplineDetail> PayrollDisciplineDetails { get; set; }

    public virtual DbSet<PayrollPeriod> PayrollPeriods { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<Shift> Shifts { get; set; }

    public virtual DbSet<WorkSchedule> WorkSchedules { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost\\MSSQLSERVER01;Initial Catalog=QLNV;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=500");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AttendanceDailySummary>(entity =>
        {
            entity.HasKey(e => e.AttendanceSummaryId).HasName("PK__Attendan__BE345AD08060B517");

            entity.HasIndex(e => new { e.EmployeeId, e.WorkDate }, "UQ_Summary_Employee_Date").IsUnique();

            entity.Property(e => e.AttendanceSummaryId).HasColumnName("AttendanceSummaryID");
            entity.Property(e => e.AttendanceStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("PRESENT", "DF_Summary_Status");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.FirstIn).HasPrecision(0);
            entity.Property(e => e.LastOut).HasPrecision(0);
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");

            entity.HasOne(d => d.Employee).WithMany(p => p.AttendanceDailySummaries)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Summary_Employees");

            entity.HasOne(d => d.Schedule).WithMany(p => p.AttendanceDailySummaries)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK_Summary_Schedules");
        });

        modelBuilder.Entity<AttendanceLog>(entity =>
        {
            entity.HasKey(e => e.AttendanceLogId).HasName("PK__Attendan__6E3D7064A3A04825");

            entity.Property(e => e.AttendanceLogId).HasColumnName("AttendanceLogID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.PunchTime).HasPrecision(0);
            entity.Property(e => e.PunchType)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Employee).WithMany(p => p.AttendanceLogs)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AttendanceLogs_Employees");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__B2079BCDFC1DE915");

            entity.HasIndex(e => e.DepartmentCode, "UQ__Departme__6EA8896DC616B78B").IsUnique();

            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.DepartmentCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DepartmentName).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(255);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04FF1C17975A1");

            entity.HasIndex(e => e.EmployeeCode, "UQ__Employee__1F6425481A045365").IsUnique();

            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EmpAddress).HasMaxLength(255);
            entity.Property(e => e.EmployeeCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.EmploymentStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("ACTIVE", "DF_Employees_Status");
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PositionId).HasColumnName("PositionID");

            entity.HasOne(d => d.Department).WithMany(p => p.Employees)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_Employees_Departments");

            entity.HasOne(d => d.Position).WithMany(p => p.Employees)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FK_Employees_Positions");
        });

        modelBuilder.Entity<EmploymentContract>(entity =>
        {
            entity.HasKey(e => e.ContractId).HasName("PK__Employme__C90D3409728398C5");

            entity.Property(e => e.ContractId).HasColumnName("ContractID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Contracts_IsActive");
            entity.Property(e => e.MonthlySalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.StandardHoursPerDay)
                .HasDefaultValue(8m, "DF_Contracts_StdHours")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.StandardWorkDays).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmploymentContracts)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Contracts_Employees");
        });

        modelBuilder.Entity<KhenThuongKyLuat>(entity =>
        {
            entity.HasKey(e => e.MaQd);

            entity.ToTable("KhenThuongKyLuat");

            entity.HasIndex(e => new { e.MaNv, e.NamApDung, e.ThangApDung }, "IX_KTKL_NhanVien_Ky");

            entity.HasIndex(e => e.SoQd, "UQ_KTKL_SoQD").IsUnique();

            entity.Property(e => e.MaQd).HasColumnName("MaQD");
            entity.Property(e => e.LyDo).HasMaxLength(500);
            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.NgayQd).HasColumnName("NgayQD");
            entity.Property(e => e.SoQd)
                .HasMaxLength(20)
                .HasColumnName("SoQD");
            entity.Property(e => e.SoTien).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("Chờ duyệt", "DF_KTKL_TrangThai");

            entity.HasOne(d => d.MaLoaiNavigation).WithMany(p => p.KhenThuongKyLuats)
                .HasForeignKey(d => d.MaLoai)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_KTKL_LoaiKTKL");

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.KhenThuongKyLuats)
                .HasForeignKey(d => d.MaNv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_KTKL_Employees");
        });

        modelBuilder.Entity<LoaiKtkl>(entity =>
        {
            entity.HasKey(e => e.MaLoai);

            entity.ToTable("LoaiKTKL");

            entity.HasIndex(e => e.TenLoai, "UQ_LoaiKTKL_TenLoai").IsUnique();

            entity.Property(e => e.MucTien).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.PhanLoai)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.TenLoai).HasMaxLength(100);
        });

        modelBuilder.Entity<OvertimeRecord>(entity =>
        {
            entity.HasKey(e => e.OvertimeId).HasName("PK__Overtime__F61430D8D6B8C2DD");

            entity.Property(e => e.OvertimeId).HasColumnName("OvertimeID");
            entity.Property(e => e.ApprovedAt).HasPrecision(0);
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.EndTime).HasPrecision(0);
            entity.Property(e => e.OvertimeMultiplier)
                .HasDefaultValue(1.50m, "DF_Overtime_Multiplier")
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.OvertimeStatus)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("PENDING", "DF_Overtime_Status");
            entity.Property(e => e.Reason).HasMaxLength(255);
            entity.Property(e => e.StartTime).HasPrecision(0);

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.OvertimeRecordApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .HasConstraintName("FK_Overtime_Approver");

            entity.HasOne(d => d.Employee).WithMany(p => p.OvertimeRecordEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Overtime_Employees");
        });

        modelBuilder.Entity<Payroll>(entity =>
        {
            entity.HasKey(e => e.PayrollId).HasName("PK__Payrolls__99DFC692D77FB015");

            entity.HasIndex(e => new { e.PayrollPeriodId, e.EmployeeId }, "UQ_Payrolls_Period_Employee").IsUnique();

            entity.Property(e => e.PayrollId).HasColumnName("PayrollID");
            entity.Property(e => e.CalculatedAt).HasPrecision(0);
            entity.Property(e => e.ContractId).HasColumnName("ContractID");
            entity.Property(e => e.DeductionTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.MonthlySalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NetPay).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.OvertimeHours).HasColumnType("decimal(9, 2)");
            entity.Property(e => e.OvertimePay).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PayrollPeriodId).HasColumnName("PayrollPeriodID");
            entity.Property(e => e.PayrollStatus)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("DRAFT", "DF_Payrolls_Status");
            entity.Property(e => e.PromotionTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StandardWorkDays).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Contract).WithMany(p => p.Payrolls)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payrolls_Contracts");

            entity.HasOne(d => d.Employee).WithMany(p => p.Payrolls)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payrolls_Employees");

            entity.HasOne(d => d.PayrollPeriod).WithMany(p => p.Payrolls)
                .HasForeignKey(d => d.PayrollPeriodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payrolls_Periods");
        });

        modelBuilder.Entity<PayrollDisciplineDetail>(entity =>
        {
            entity.HasKey(e => e.PayrollDisciplineDetailId).HasName("PK__PayrollD__6CF46017E5DCD61B");

            entity.HasIndex(e => new { e.PayrollId, e.MaQd }, "UQ_PayrollDisciplineDetails").IsUnique();

            entity.Property(e => e.PayrollDisciplineDetailId).HasColumnName("PayrollDisciplineDetailID");
            entity.Property(e => e.MaQd).HasColumnName("MaQD");
            entity.Property(e => e.PayrollId).HasColumnName("PayrollID");

            entity.HasOne(d => d.MaQdNavigation).WithMany(p => p.PayrollDisciplineDetails)
                .HasForeignKey(d => d.MaQd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayrollDisciplineDetails_KhenThuongKyLuat");

            entity.HasOne(d => d.Payroll).WithMany(p => p.PayrollDisciplineDetails)
                .HasForeignKey(d => d.PayrollId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayrollDisciplineDetails_Payrolls");
        });

        modelBuilder.Entity<PayrollPeriod>(entity =>
        {
            entity.HasKey(e => e.PayrollPeriodId).HasName("PK__PayrollP__06190D569D3434A9");

            entity.HasIndex(e => new { e.StartDate, e.EndDate }, "UQ_PayrollPeriods_Dates").IsUnique();

            entity.Property(e => e.PayrollPeriodId).HasColumnName("PayrollPeriodID");
            entity.Property(e => e.PeriodName).HasMaxLength(50);
            entity.Property(e => e.PeriodStatus)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("OPEN", "DF_PayrollPeriods_Status");
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.PositionId).HasName("PK__Position__60BB9A591E19B87B");

            entity.HasIndex(e => e.PositionCode, "UQ__Position__83745B0296B5B91A").IsUnique();

            entity.Property(e => e.PositionId).HasColumnName("PositionID");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.PositionCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PositionName).HasMaxLength(100);
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(e => e.ShiftId).HasName("PK__Shifts__C0A838E18C6BD674");

            entity.HasIndex(e => e.ShiftCode, "UQ__Shifts__9377D5621D3AD350").IsUnique();

            entity.Property(e => e.ShiftId).HasColumnName("ShiftID");
            entity.Property(e => e.EndTime).HasPrecision(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Shifts_IsActive");
            entity.Property(e => e.ShiftCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ShiftName).HasMaxLength(100);
            entity.Property(e => e.StartTime).HasPrecision(0);
        });

        modelBuilder.Entity<WorkSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__WorkSche__9C8A5B699D74D051");

            entity.HasIndex(e => new { e.EmployeeId, e.WorkDate }, "UQ_Schedules_Employee_Date").IsUnique();

            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.ScheduleStatus)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("WORK", "DF_Schedules_Status");
            entity.Property(e => e.ShiftId).HasColumnName("ShiftID");

            entity.HasOne(d => d.Employee).WithMany(p => p.WorkSchedules)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Schedules_Employees");

            entity.HasOne(d => d.Shift).WithMany(p => p.WorkSchedules)
                .HasForeignKey(d => d.ShiftId)
                .HasConstraintName("FK_Schedules_Shifts");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
