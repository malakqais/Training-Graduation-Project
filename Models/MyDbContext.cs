using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Graduation_Project.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<Contact> Contacts { get; set; }

    public virtual DbSet<Favorite> Favorites { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<ReadyMadeItem> ReadyMadeItems { get; set; }

    public virtual DbSet<Tailor> Tailors { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Malak;Database=tailor_hub;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__bookings__3213E83F05244CAE");

            entity.ToTable("bookings");

            entity.HasIndex(e => e.BookingNumber, "UQ__bookings__CB36BB4D2F61D4EE").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BookingDate).HasColumnName("bookingDate");
            entity.Property(e => e.BookingNumber)
                .HasMaxLength(50)
                .HasColumnName("bookingNumber");
            entity.Property(e => e.BookingTime)
                .HasMaxLength(20)
                .HasColumnName("bookingTime");
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .HasColumnName("city");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("fullName");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.Phone)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("phone");
            entity.Property(e => e.Price)
                .HasDefaultValue(0.0)
                .HasColumnName("price");
            entity.Property(e => e.Service)
                .HasMaxLength(255)
                .HasColumnName("service");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("قيد المراجعة")
                .HasColumnName("status");
            entity.Property(e => e.TailorId).HasColumnName("tailorId");
            entity.Property(e => e.UserId).HasColumnName("userId");

            entity.HasOne(d => d.Tailor).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.TailorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_bookings_tailors");

            entity.HasOne(d => d.User).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_bookings_users");
        });

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__contacts__3213E83F8A176251");

            entity.ToTable("contacts");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("fullName");
            entity.Property(e => e.Message).HasColumnName("message");
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__favorite__3213E83F92FB034A");

            entity.ToTable("favorites");

            entity.HasIndex(e => new { e.UserId, e.TailorId }, "UC_favorites").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.TailorId).HasColumnName("tailorId");
            entity.Property(e => e.UserId).HasColumnName("userId");

            entity.HasOne(d => d.Tailor).WithMany(p => p.Favorites)
                .HasForeignKey(d => d.TailorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__favorites__tailo__3A81B327");

            entity.HasOne(d => d.User).WithMany(p => p.Favorites)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__favorites__userI__398D8EEE");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__orders__3213E83FDCC9D41A");

            entity.ToTable("orders");

            entity.HasIndex(e => e.OrderNumber, "UQ__orders__6296129F07260748").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Arm)
                .HasMaxLength(50)
                .HasColumnName("arm");
            entity.Property(e => e.Chest)
                .HasMaxLength(50)
                .HasColumnName("chest");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("fullName");
            entity.Property(e => e.Hips)
                .HasMaxLength(50)
                .HasColumnName("hips");
            entity.Property(e => e.Length)
                .HasMaxLength(50)
                .HasColumnName("length");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(50)
                .HasColumnName("orderNumber");
            entity.Property(e => e.Phone)
                .HasMaxLength(10)
                .HasColumnName("phone");
            entity.Property(e => e.Price)
                .HasMaxLength(50)
                .HasColumnName("price");
            entity.Property(e => e.Service)
                .HasMaxLength(255)
                .HasColumnName("service");
            entity.Property(e => e.Shoulder)
                .HasMaxLength(50)
                .HasColumnName("shoulder");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("قيد المراجعة")
                .HasColumnName("status");
            entity.Property(e => e.TailorId).HasColumnName("tailorId");
            entity.Property(e => e.Time).HasColumnName("time");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
            entity.Property(e => e.UserId).HasColumnName("userId");
            entity.Property(e => e.Waist)
                .HasMaxLength(50)
                .HasColumnName("waist");

            entity.HasOne(d => d.Tailor).WithMany(p => p.Orders)
                .HasForeignKey(d => d.TailorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__orders__tailorId__32E0915F");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__orders__userId__31EC6D26");
        });

        modelBuilder.Entity<ReadyMadeItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ready_ma__3213E83FD0584690");

            entity.ToTable("ready_made_items");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AvailableColors)
                .HasDefaultValue("[]")
                .HasColumnName("availableColors");
            entity.Property(e => e.AvailableSizes)
                .HasDefaultValue("[]")
                .HasColumnName("availableSizes");
            entity.Property(e => e.Category)
                .HasMaxLength(100)
                .HasColumnName("category");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdAt");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Gallery)
                .HasDefaultValue("[]")
                .HasColumnName("gallery");
            entity.Property(e => e.ImageUrl).HasColumnName("imageUrl");
            entity.Property(e => e.IsAvailable)
                .HasDefaultValue(true)
                .HasColumnName("isAvailable");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("price");
            entity.Property(e => e.TailorId).HasColumnName("tailorId");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");

            entity.HasOne(d => d.Tailor).WithMany(p => p.ReadyMadeItems)
                .HasForeignKey(d => d.TailorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ready_made_items_tailors");
        });

        modelBuilder.Entity<Tailor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tailors__3213E83F6DC1F2B7");

            entity.ToTable("tailors");

            entity.HasIndex(e => e.Slug, "UQ__tailors__32DD1E4CD95EC35A").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__tailors__AB6E6164C2D69F25").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Avatar).HasColumnName("avatar");
            entity.Property(e => e.Bio).HasColumnName("bio");
            entity.Property(e => e.City)
                .HasMaxLength(10)
                .HasColumnName("city");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.Gallery)
                .HasDefaultValue("[]")
                .HasColumnName("gallery");
            entity.Property(e => e.IsSeeded)
                .HasDefaultValue(false)
                .HasColumnName("isSeeded");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasDefaultValue(0.0)
                .HasColumnName("price");
            entity.Property(e => e.Rate)
                .HasDefaultValue(0.0)
                .HasColumnName("rate");
            entity.Property(e => e.Service)
                .HasMaxLength(255)
                .HasColumnName("service");
            entity.Property(e => e.Slug)
                .HasMaxLength(100)
                .HasColumnName("slug");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__users__3213E83FB35CD4D7");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "UQ__users__AB6E6164FAC1983D").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Bio).HasColumnName("bio");
            entity.Property(e => e.City)
                .HasMaxLength(10)
                .HasColumnName("city");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("fullName");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("phone");
            entity.Property(e => e.UserType)
                .HasMaxLength(10)
                .HasDefaultValue("customer")
                .HasColumnName("userType");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
