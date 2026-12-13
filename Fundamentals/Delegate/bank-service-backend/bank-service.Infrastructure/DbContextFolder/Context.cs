using bank_service.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace bank_service.Infrastructure
{
    public class Context : DbContext
    {

        public Context(DbContextOptions<Context> options) : base(options)

        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id)
                    .HasDefaultValueSql("NEWSEQUENTIALID()");
            });
            modelBuilder.Entity<Customer>().Property(x => x.FirstName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Customer>().Property(x => x.LastName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Customer>().Property(x => x.Email).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Customer>().Property(x => x.PhoneNumber).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Customer>().Property(x => x.CreatedDate).IsRequired().HasDefaultValueSql("GETDATE()"); ;
            modelBuilder.Entity<Customer>().Property(x => x.CustomerType).IsRequired(); 


            modelBuilder.Entity<Account>(entity =>
            {

                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id)
                    .HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.Property(x => x.AccountNumber)
                    .IsRequired()
                    .HasMaxLength(50);


                entity.Property(x => x.AccountType)
                    .IsRequired()
                    .HasMaxLength(50);


                entity.Property(x => x.Currency)
                    .IsRequired()
                    .HasMaxLength(10);


                entity.Property(x => x.CurrentBalance)
                    .HasColumnType("decimal(18,2)");


                entity.Property(x => x.CreatedDate)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasOne(x => x.Customer)
                    .WithMany(x => x.Accounts)
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);


                entity.HasMany(x => x.Transactions)
                    .WithOne(x => x.Account)
                    .HasForeignKey(x => x.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);


                entity.HasMany(x => x.MonthlyStatements)
                    .WithOne(x => x.Account)
                    .HasForeignKey(x => x.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);


                entity.HasIndex(x => x.AccountNumber)
                    .IsUnique();
            });


            modelBuilder.Entity<MonthlyStatement>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id)
                    .HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.Property(x => x.StatementMonth)
                    .IsRequired();


                entity.Property(x => x.StatementYear)
                    .IsRequired();

                entity.Property(x => x.TotalCredit)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();


                entity.Property(x => x.TotalDebit)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();


                entity.Property(x => x.StatementStatus)
                    .HasMaxLength(50)
                    .IsRequired();


                entity.Property(x => x.GeneratedDate)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasOne(x => x.Account)
                    .WithMany(x => x.MonthlyStatements)
                    .HasForeignKey(x => x.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);

             
            });


            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id)
                    .HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.Property(x => x.TransactionReference)
                    .IsRequired()
                    .HasMaxLength(100);


                entity.Property(x => x.TransactionType)
                    .IsRequired()
                    .HasMaxLength(50);


                entity.Property(x => x.Amount)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();


                entity.Property(x => x.Description)
                    .HasMaxLength(500);


                entity.Property(x => x.TransactionDate)
                    .IsRequired().HasDefaultValueSql("GETDATE()");


                entity.Property(x => x.CreatedDate)
                    .HasDefaultValueSql("GETDATE()");


                entity.HasOne(x => x.Account)
                    .WithMany(x => x.Transactions)
                    .HasForeignKey(x => x.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => x.TransactionReference)
                    .IsUnique();
            });


            base.OnModelCreating(modelBuilder);
        }


        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> accounts { get; set; }
        public DbSet<Transaction> transactions { get; set; }
        public DbSet<MonthlyStatement> monthlyStatements { get; set; }

    }
}
