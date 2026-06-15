using System;
using System.Collections.Generic;
using BusinessCollateral.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessCollateral.Api.Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<Collateral_Deposit> Collateral_Deposits { get; set; }

    public virtual DbSet<Collateral_Machine_Registered> Collateral_Machine_Registereds { get; set; }

    public virtual DbSet<Collateral_Machine_Unregistered> Collateral_Machine_Unregistereds { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<Debtor> Debtors { get; set; }

    public virtual DbSet<Deposit_Account_Type> Deposit_Account_Types { get; set; }

    public virtual DbSet<Guarantor> Guarantors { get; set; }

    public virtual DbSet<Loan_Account> Loan_Accounts { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<Person_Type> Person_Types { get; set; }

    public virtual DbSet<Prefix> Prefixes { get; set; }

    public virtual DbSet<Signatory> Signatories { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Branch>(entity =>
        {
            entity.ToTable("Branch");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Collateral_Deposit>(entity =>
        {
            entity.ToTable("Collateral_Deposit");

            entity.Property(e => e.Account_Name).HasMaxLength(50);
            entity.Property(e => e.Account_No).HasMaxLength(50);
            entity.Property(e => e.Branch_Owner).HasMaxLength(50);
            entity.Property(e => e.Collateral_Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Collateral_Amount_Text).HasMaxLength(50);
            entity.Property(e => e.Collateral_Value).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Collateral_Value_Text).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Contract).WithMany(p => p.Collateral_Deposits)
                .HasForeignKey(d => d.Contract_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Collateral_Deposit_Contract");

            entity.HasOne(d => d.Deposit_Account_Type).WithMany(p => p.Collateral_Deposits)
                .HasForeignKey(d => d.Deposit_Account_Type_Id)
                .HasConstraintName("FK_Collateral_Deposit_Deposit_Account_Type");
        });

        modelBuilder.Entity<Collateral_Machine_Registered>(entity =>
        {
            entity.ToTable("Collateral_Machine_Registered");

            entity.Property(e => e.Alley).HasMaxLength(50);
            entity.Property(e => e.Asset_Group).HasMaxLength(50);
            entity.Property(e => e.Brand).HasMaxLength(50);
            entity.Property(e => e.Collateral_Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Collateral_Amount_Text).HasMaxLength(50);
            entity.Property(e => e.Collateral_Value).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Collateral_Value_Text).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Doc_No).HasMaxLength(50);
            entity.Property(e => e.Floor).HasMaxLength(50);
            entity.Property(e => e.Issuing_Agency).HasMaxLength(50);
            entity.Property(e => e.Machine_List).HasMaxLength(50);
            entity.Property(e => e.Machine_Name).HasMaxLength(50);
            entity.Property(e => e.Machine_Type).HasMaxLength(50);
            entity.Property(e => e.Model).HasMaxLength(50);
            entity.Property(e => e.Postal_Code).HasMaxLength(50);
            entity.Property(e => e.Production_Country).HasMaxLength(50);
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.Purchase_Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Reg_No).HasMaxLength(50);
            entity.Property(e => e.Reg_Type).HasMaxLength(50);
            entity.Property(e => e.Remark).HasMaxLength(50);
            entity.Property(e => e.Road).HasMaxLength(50);
            entity.Property(e => e.Serial_No).HasMaxLength(50);
            entity.Property(e => e.Sub_District).HasMaxLength(50);
            entity.Property(e => e.Usage_Status).HasMaxLength(50);
            entity.Property(e => e.Village).HasMaxLength(50);

            entity.HasOne(d => d.Contract).WithMany(p => p.Collateral_Machine_Registereds)
                .HasForeignKey(d => d.Contract_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Collateral_Machine_Registered_Contract");
        });

        modelBuilder.Entity<Collateral_Machine_Unregistered>(entity =>
        {
            entity.ToTable("Collateral_Machine_Unregistered");

            entity.Property(e => e.Alley).HasMaxLength(50);
            entity.Property(e => e.Asset_Group).HasMaxLength(50);
            entity.Property(e => e.Brand).HasMaxLength(50);
            entity.Property(e => e.Collateral_Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Collateral_Amount_Text).HasMaxLength(50);
            entity.Property(e => e.Collateral_Value).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Collateral_Value_Text).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Floor).HasMaxLength(50);
            entity.Property(e => e.Machine_List).HasMaxLength(50);
            entity.Property(e => e.Machine_Name).HasMaxLength(50);
            entity.Property(e => e.Machine_Type).HasMaxLength(50);
            entity.Property(e => e.Model).HasMaxLength(50);
            entity.Property(e => e.Postal_Code).HasMaxLength(50);
            entity.Property(e => e.Production_Country).HasMaxLength(50);
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.Purchase_Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Road).HasMaxLength(50);
            entity.Property(e => e.Serial_No).HasMaxLength(50);
            entity.Property(e => e.Sub_District).HasMaxLength(50);
            entity.Property(e => e.Usage_Status).HasMaxLength(50);
            entity.Property(e => e.Village).HasMaxLength(50);

            entity.HasOne(d => d.Contract).WithMany(p => p.Collateral_Machine_Unregistereds)
                .HasForeignKey(d => d.Contract_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Collateral_Machine_Unregistered_Contract");
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.ToTable("Contract");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");

            entity.HasOne(d => d.Branch).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.Branch_Id)
                .HasConstraintName("FK_Contract_Branch");

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.ContractCreateByNavigations)
                .HasForeignKey(d => d.CreateBy)
                .HasConstraintName("FK_Contract_User");

            entity.HasOne(d => d.UpdateByNavigation).WithMany(p => p.ContractUpdateByNavigations)
                .HasForeignKey(d => d.UpdateBy)
                .HasConstraintName("FK_Contract_User1");
        });

        modelBuilder.Entity<Debtor>(entity =>
        {
            entity.ToTable("Debtor");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Contract).WithMany(p => p.Debtors)
                .HasForeignKey(d => d.Contract_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Debtor_Contract");

            entity.HasOne(d => d.Person).WithMany(p => p.Debtors)
                .HasForeignKey(d => d.Person_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Debtor_Person");
        });

        modelBuilder.Entity<Deposit_Account_Type>(entity =>
        {
            entity.ToTable("Deposit_Account_Type");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Guarantor>(entity =>
        {
            entity.ToTable("Guarantor");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Contract).WithMany(p => p.Guarantors)
                .HasForeignKey(d => d.Contract_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Guarantor_Contract");

            entity.HasOne(d => d.Person).WithMany(p => p.Guarantors)
                .HasForeignKey(d => d.Person_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Guarantor_Person");
        });

        modelBuilder.Entity<Loan_Account>(entity =>
        {
            entity.ToTable("Loan_Account");

            entity.Property(e => e.Account_No).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Credit_Limit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Creditor_Name).HasMaxLength(50);
            entity.Property(e => e.Interest_Rate).HasColumnType("decimal(6, 3)");

            entity.HasOne(d => d.Contract).WithMany(p => p.Loan_Accounts)
                .HasForeignKey(d => d.Contract_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Loan_Account_Contract");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("Person");

            entity.Property(e => e.Address_No).HasMaxLength(50);
            entity.Property(e => e.Alley).HasMaxLength(50);
            entity.Property(e => e.Building).HasMaxLength(50);
            entity.Property(e => e.Cif).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.First_Name).HasMaxLength(50);
            entity.Property(e => e.Floor).HasMaxLength(50);
            entity.Property(e => e.Group_Code).HasMaxLength(50);
            entity.Property(e => e.Id_Card_No).HasMaxLength(50);
            entity.Property(e => e.Last_Name).HasMaxLength(50);
            entity.Property(e => e.Moo).HasMaxLength(50);
            entity.Property(e => e.Nationality).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Postal_Code).HasMaxLength(50);
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.Road).HasMaxLength(50);
            entity.Property(e => e.Room_No).HasMaxLength(50);
            entity.Property(e => e.Sub_District).HasMaxLength(50);
            entity.Property(e => e.Village).HasMaxLength(50);

            entity.HasOne(d => d.Person_Type).WithMany(p => p.People)
                .HasForeignKey(d => d.Person_Type_Id)
                .HasConstraintName("FK_Person_Person_Type");

            entity.HasOne(d => d.Prefix).WithMany(p => p.People)
                .HasForeignKey(d => d.Prefix_Id)
                .HasConstraintName("FK_Person_Prefix");
        });

        modelBuilder.Entity<Person_Type>(entity =>
        {
            entity.ToTable("Person_Type");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Prefix>(entity =>
        {
            entity.ToTable("Prefix");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Signatory>(entity =>
        {
            entity.ToTable("Signatory");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Contract).WithMany(p => p.Signatories)
                .HasForeignKey(d => d.Contract_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Signatory_Contract");

            entity.HasOne(d => d.Receiver_User).WithMany(p => p.SignatoryReceiver_Users)
                .HasForeignKey(d => d.Receiver_User_Id)
                .HasConstraintName("FK_Signatory_User");

            entity.HasOne(d => d.Witness1_User).WithMany(p => p.SignatoryWitness1_Users)
                .HasForeignKey(d => d.Witness1_User_Id)
                .HasConstraintName("FK_Signatory_User1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.First_Name).HasMaxLength(50);
            entity.Property(e => e.Last_Name).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.Prefix).WithMany(p => p.Users)
                .HasForeignKey(d => d.Prefix_Id)
                .HasConstraintName("FK_User_Prefix");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
