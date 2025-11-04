using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PolicyManagement.Models;

namespace PolicyManagement.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    public virtual DbSet<AttendanceLog> AttendanceLogs { get; set; }

    public virtual DbSet<Adjustattendance> Adjustattendances { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Leaf> Leaves { get; set; }

    public virtual DbSet<LeaveBalance> LeaveBalances { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<UserNew> UserNews { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost\\SQLEXPRESS;Initial Catalog=VILLADB;User ID=myuseranupam;Password=anupam@123;Encrypt=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AttendanceLog>(entity =>
        {
            entity.HasKey(e => e.AttendanceId).HasName("PK__Attendan__8B69261CCE9DB33A");

            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false);
        });
        modelBuilder.Entity<Adjustattendance>(entity =>
        {
            entity.HasKey(e => e.AdjustId).HasName("PK__adjustat__13D9193A08C26395");

            entity.ToTable("adjustattendance");

            entity.Property(e => e.AdjustStatus)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.Adjustattendances)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__adjustatt__UserI__3CBF0154");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("PK__Company__2D971CACBBDCD11F");

            entity.ToTable("Company");

            entity.Property(e => e.CompanyName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Leaf>(entity =>
        {
            entity.HasKey(e => e.LeaveId).HasName("PK__Leaves__796DB959B7461154");

            entity.Property(e => e.LeaveStatus)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Reason)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.Leaves)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Leaves__UserId__15A53433");
        });

        modelBuilder.Entity<LeaveBalance>(entity =>
        {
            entity.HasKey(e => e.LeaveBalanceId).HasName("PK__LeaveBal__8A68C4A27A51EBC4");

            entity.ToTable("LeaveBalance");

            entity.HasOne(d => d.User).WithMany(p => p.LeaveBalances)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__LeaveBala__UserI__220B0B18");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("PK__Permissi__EFA6FB2F0B2CCE3D");

            entity.Property(e => e.ActionMethod).HasMaxLength(100);
            entity.Property(e => e.Resource).HasMaxLength(100);

            entity.HasOne(d => d.User).WithMany(p => p.Permissions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Permissio__UserI__28B808A7");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__ROLES__8AFACE1A8AAFAD89");

            entity.ToTable("ROLES");

            entity.Property(e => e.RoleName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UserNew>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User_New__1788CC4C79CE6DA6");

            entity.ToTable("User_New");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Company).WithMany(p => p.UserNews)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK__User_New__Compan__11D4A34F");

            entity.HasOne(d => d.Role).WithMany(p => p.UserNews)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__User_New__RoleId__12C8C788");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
