using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace QuanLiXeBuyt.Models;

public partial class BusContext : DbContext
{
    public BusContext()
    {
    }

    public BusContext(DbContextOptions<BusContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Assignment> Assignments { get; set; }

    public virtual DbSet<Bus> Buses { get; set; }

    public virtual DbSet<Revenue> Revenues { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Route> Routes { get; set; }

    public virtual DbSet<Routedetail> Routedetails { get; set; }

    public virtual DbSet<Stop> Stops { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<Tickettype> Tickettypes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=quanlyxebuyt;uid=root;pwd=123456", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.43-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PRIMARY");

            entity.ToTable("assignments");

            entity.HasIndex(e => e.BusId, "BusID");

            entity.HasIndex(e => e.DriverId, "DriverID");

            entity.HasIndex(e => e.RouteId, "RouteID");

            entity.Property(e => e.AssignmentId).HasColumnName("AssignmentID");
            entity.Property(e => e.BusId).HasColumnName("BusID");
            entity.Property(e => e.DriverId).HasColumnName("DriverID");
            entity.Property(e => e.RouteId)
                .HasMaxLength(10)
                .HasColumnName("RouteID");

            entity.HasOne(d => d.Bus).WithMany(p => p.Assignments)
                .HasForeignKey(d => d.BusId)
                .HasConstraintName("assignments_ibfk_2");

            entity.HasOne(d => d.Driver).WithMany(p => p.Assignments)
                .HasForeignKey(d => d.DriverId)
                .HasConstraintName("assignments_ibfk_3");

            entity.HasOne(d => d.Route).WithMany(p => p.Assignments)
                .HasForeignKey(d => d.RouteId)
                .HasConstraintName("assignments_ibfk_1");
        });

        modelBuilder.Entity<Bus>(entity =>
        {
            entity.HasKey(e => e.BusId).HasName("PRIMARY");

            entity.ToTable("buses");

            entity.HasIndex(e => e.RouteId, "FK_Buses_Routes");

            entity.HasIndex(e => e.LicensePlate, "LicensePlate").IsUnique();

            entity.Property(e => e.BusId).HasColumnName("BusID");
            entity.Property(e => e.ImagePath).HasMaxLength(500);
            entity.Property(e => e.LicensePlate).HasMaxLength(20);
            entity.Property(e => e.RouteId)
                .HasMaxLength(10)
                .HasColumnName("RouteID");
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Route).WithMany(p => p.Buses)
                .HasForeignKey(d => d.RouteId)
                .HasConstraintName("FK_Buses_Routes");
        });

        modelBuilder.Entity<Revenue>(entity =>
        {
            entity.HasKey(e => e.RevenueId).HasName("PRIMARY");

            entity.ToTable("revenue");

            entity.HasIndex(e => e.AssignmentId, "AssignmentID");

            entity.Property(e => e.RevenueId).HasColumnName("RevenueID");
            entity.Property(e => e.AssignmentId).HasColumnName("AssignmentID");

            entity.HasOne(d => d.Assignment).WithMany(p => p.Revenues)
                .HasForeignKey(d => d.AssignmentId)
                .HasConstraintName("revenue_ibfk_1");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PRIMARY");

            entity.ToTable("roles");

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.HasKey(e => e.RouteId).HasName("PRIMARY");

            entity.ToTable("routes");

            entity.Property(e => e.RouteId)
                .HasMaxLength(10)
                .HasColumnName("RouteID");
            entity.Property(e => e.EndStopId).HasColumnName("EndStopID");
            entity.Property(e => e.RouteName).HasMaxLength(255);
            entity.Property(e => e.StartStopId).HasColumnName("StartStopID");
            entity.HasOne(d => d.StartStop).WithMany().HasForeignKey(d => d.StartStopId);
            entity.HasOne(d => d.EndStop).WithMany().HasForeignKey(d => d.EndStopId);
        });

        modelBuilder.Entity<Routedetail>(entity =>
        {
            entity.HasKey(e => new { e.RouteId, e.StopId, e.Direction })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity.ToTable("routedetails");

            entity.HasIndex(e => e.StopId, "StopID");

            entity.Property(e => e.RouteId)
                .HasMaxLength(10)
                .HasColumnName("RouteID");
            entity.Property(e => e.StopId).HasColumnName("StopID");

            entity.HasOne(d => d.Route).WithMany(p => p.Routedetails)
                .HasForeignKey(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("routedetails_ibfk_1");

            entity.HasOne(d => d.Stop).WithMany(p => p.Routedetails)
                .HasForeignKey(d => d.StopId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("routedetails_ibfk_2");
        });

        modelBuilder.Entity<Stop>(entity =>
        {
            entity.HasKey(e => e.StopId).HasName("PRIMARY");

            entity.ToTable("stops");

            entity.Property(e => e.StopId).HasColumnName("StopID");
            entity.Property(e => e.StopName).HasMaxLength(255);
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("PRIMARY");

            entity.ToTable("tickets");

            entity.HasIndex(e => e.Qrcode, "QRCode").IsUnique();

            entity.HasIndex(e => e.TypeId, "TypeID");

            entity.HasIndex(e => e.UserId, "UserID");

            entity.Property(e => e.TicketId).HasColumnName("TicketID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.Qrcode).HasColumnName("QRCode");
            entity.Property(e => e.TypeId).HasColumnName("TypeID");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Type).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.TypeId)
                .HasConstraintName("tickets_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("tickets_ibfk_2");
        });

        modelBuilder.Entity<Tickettype>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PRIMARY");

            entity.ToTable("tickettypes");

            entity.Property(e => e.TypeId).HasColumnName("TypeID");
            entity.Property(e => e.TypeName).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.RoleId, "RoleID");

            entity.HasIndex(e => e.Username, "Username").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("users_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
