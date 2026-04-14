using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace House_hold.Models;

public partial class TransactionContext : DbContext
{
    public TransactionContext()
    {
    }

    public TransactionContext(DbContextOptions<TransactionContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Transaction> Transactions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\thetl\\OneDrive\\Desktop\\OIC\\1年生後期\\プログラミングII\\課題\\第二回課題解決\\House_hold\\House_hold\\House_Hold.mdf;Integrated Security=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.TranId).HasName("PK__Transact__950EE6D00845AF21");

            entity.ToTable("Transaction");

            entity.Property(e => e.TranId).HasColumnName("Tran_ID");
            entity.Property(e => e.TranAmount).HasColumnName("Tran_Amount");
            entity.Property(e => e.TranDate)
                .HasColumnType("date")
                .HasColumnName("Tran_Date");
            entity.Property(e => e.TranNote)
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Tran_note");
            entity.Property(e => e.TranType).HasColumnName("Tran_Type");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
