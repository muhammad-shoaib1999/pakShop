using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace pakShop.Models;

public partial class PakShopContext : DbContext
{
    public PakShopContext()
    {
    }

    public PakShopContext(DbContextOptions<PakShopContext> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("server=LAB5-131; database=PakShop; user=sa; password=aptech; TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UId).HasName("PK__Users__DD771E5CEB304C38");

            entity.Property(e => e.UId).HasColumnName("uId");
            entity.Property(e => e.UAge).HasColumnName("uAge");
            entity.Property(e => e.UEmail)
                .HasMaxLength(55)
                .IsUnicode(false)
                .HasColumnName("uEmail");
            entity.Property(e => e.UName)
                .HasMaxLength(55)
                .IsUnicode(false)
                .HasColumnName("uName");
            entity.Property(e => e.UPassword)
                .HasMaxLength(55)
                .IsUnicode(false)
                .HasColumnName("uPassword");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
