using Microsoft.EntityFrameworkCore;
using LoanManagement.DataAccess.Models;

namespace LoanManagement.DataAccess.Data
{
    public class LoanManagementDbContext : DbContext
    {
        public LoanManagementDbContext(DbContextOptions<LoanManagementDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<LoanType> LoanTypes { get; set; }
        public DbSet<LoanApplication> LoanApplications { get; set; }
        public DbSet<LoanDetails> LoanDetails { get; set; }
        public DbSet<EMISchedule> EMISchedules { get; set; }
        public DbSet<LoanPayment> LoanPayments { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User configurations
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Role configurations
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();

            // Additional indexes for performance
            modelBuilder.Entity<LoanApplication>()
                .HasIndex(la => la.Status);

            modelBuilder.Entity<EMISchedule>()
                .HasIndex(e => e.DueDate);

            modelBuilder.Entity<LoanPayment>()
                .HasIndex(lp => lp.PaymentDate);

            // LoanApplication relationships
            modelBuilder.Entity<LoanApplication>()
                .HasOne(la => la.User)
                .WithMany(u => u.LoanApplications)
                .HasForeignKey(la => la.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanApplication>()
                .HasOne(la => la.LoanType)
                .WithMany(lt => lt.LoanApplications)
                .HasForeignKey(la => la.LoanTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // LoanDetails relationships
            modelBuilder.Entity<LoanDetails>()
                .HasOne(ld => ld.LoanApplication)
                .WithOne()
                .HasForeignKey<LoanDetails>(ld => ld.LoanApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            // EMISchedule relationships
            modelBuilder.Entity<EMISchedule>()
                .HasOne(e => e.LoanDetails)
                .WithMany(ld => ld.EMISchedules)
                .HasForeignKey(e => e.LoanId)
                .OnDelete(DeleteBehavior.Cascade);

            // LoanPayment relationships
            modelBuilder.Entity<LoanPayment>()
                .HasOne(lp => lp.EMISchedule)
                .WithMany(e => e.LoanPayments)
                .HasForeignKey(lp => lp.EMIId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanPayment>()
                .HasOne(lp => lp.LoanDetails)
                .WithMany(ld => ld.LoanPayments)
                .HasForeignKey(lp => lp.LoanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Document relationships
            modelBuilder.Entity<Document>()
                .HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Document>()
                .HasOne(d => d.LoanApplication)
                .WithMany(la => la.Documents)
                .HasForeignKey(d => d.LoanApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Notification relationships
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // SupportTicket relationships
            modelBuilder.Entity<SupportTicket>()
                .HasOne(st => st.User)
                .WithMany(u => u.SupportTickets)
                .HasForeignKey(st => st.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // AuditLog relationships
            modelBuilder.Entity<AuditLog>()
                .HasOne(al => al.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(al => al.PerformedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // RefreshToken relationships
            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => rt.Token)
                .IsUnique();

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => rt.UserId);

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => rt.ExpiresAt);

            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // UserPreference relationships
            modelBuilder.Entity<UserPreference>()
                .HasIndex(up => new { up.UserId, up.Key })
                .IsUnique();

            modelBuilder.Entity<UserPreference>()
                .HasOne(up => up.User)
                .WithMany(u => u.UserPreferences)
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // BankAccount relationships
            modelBuilder.Entity<BankAccount>()
                .HasIndex(ba => new { ba.UserId, ba.AccountNumber })
                .IsUnique();

            modelBuilder.Entity<BankAccount>()
                .HasOne(ba => ba.User)
                .WithMany(u => u.BankAccounts)
                .HasForeignKey(ba => ba.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LoanApplication>()
                .HasOne(la => la.BankAccount)
                .WithMany(ba => ba.LoanApplications)
                .HasForeignKey(la => la.BankAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<LoanPayment>()
                .HasOne(lp => lp.BankAccount)
                .WithMany(ba => ba.LoanPayments)
                .HasForeignKey(lp => lp.BankAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            // Decimal precision configurations
            modelBuilder.Entity<User>()
                .Property(u => u.MonthlySalary)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LoanApplication>()
                .Property(la => la.RequestedAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LoanDetails>()
                .Property(ld => ld.SanctionedAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LoanDetails>()
                .Property(ld => ld.InterestRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<LoanType>()
                .Property(lt => lt.InterestRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<EMISchedule>()
                .Property(e => e.PrincipalComponent)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EMISchedule>()
                .Property(e => e.InterestComponent)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LoanPayment>()
                .Property(lp => lp.AmountPaid)
                .HasPrecision(18, 2);

            // Data Seeding
            SeedData(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = Models.Enums.RoleType.Admin },
                new Role { RoleId = 2, RoleName = Models.Enums.RoleType.LoanOfficer },
                new Role { RoleId = 3, RoleName = Models.Enums.RoleType.Customer }
            );

            // Seed Loan Types
            modelBuilder.Entity<LoanType>().HasData(
                new LoanType { LoanTypeId = 1, TypeName = "Personal Loan", InterestRate = 10.5m, MinAmount = 10000, MaxAmount = 500000, MinTenureMonths = 6, MaxTenureMonths = 60, ProcessingFee = 1.5m, IsActive = true, Description = "Quick personal loans for your immediate needs", CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new LoanType { LoanTypeId = 2, TypeName = "Home Loan", InterestRate = 8.5m, MinAmount = 500000, MaxAmount = 10000000, MinTenureMonths = 60, MaxTenureMonths = 360, ProcessingFee = 0.5m, IsActive = true, Description = "Affordable home loans with flexible repayment options", CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new LoanType { LoanTypeId = 3, TypeName = "Car Loan", InterestRate = 9.0m, MinAmount = 100000, MaxAmount = 2000000, MinTenureMonths = 12, MaxTenureMonths = 84, ProcessingFee = 1.0m, IsActive = true, Description = "Drive your dream car with our competitive car loans", CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new LoanType { LoanTypeId = 4, TypeName = "Education Loan", InterestRate = 7.5m, MinAmount = 50000, MaxAmount = 2000000, MinTenureMonths = 12, MaxTenureMonths = 180, ProcessingFee = 0.5m, IsActive = true, Description = "Invest in your future with our education loans", CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new LoanType { LoanTypeId = 5, TypeName = "Business Loan", InterestRate = 11.0m, MinAmount = 100000, MaxAmount = 5000000, MinTenureMonths = 12, MaxTenureMonths = 120, ProcessingFee = 2.0m, IsActive = true, Description = "Grow your business with our flexible business loans", CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) }
            );

            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, FirstName = "Admin", LastName = "User", Email = "admin@loanmanagement.com", PhoneNumber = "9876543210", PasswordHash = "$2a$11$hashedpassword1", RoleId = 1, IsActive = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new User { UserId = 2, FirstName = "John", LastName = "Officer", Email = "john.officer@loanmanagement.com", PhoneNumber = "9876543211", PasswordHash = "$2a$11$hashedpassword2", RoleId = 2, IsActive = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new User { UserId = 3, FirstName = "Alice", LastName = "Johnson", Email = "alice.johnson@email.com", PhoneNumber = "9876543212", PasswordHash = "$2a$11$hashedpassword3", RoleId = 3, IsActive = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new User { UserId = 4, FirstName = "Bob", LastName = "Smith", Email = "bob.smith@email.com", PhoneNumber = "9876543213", PasswordHash = "$2a$11$hashedpassword4", RoleId = 3, IsActive = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new User { UserId = 5, FirstName = "Carol", LastName = "Davis", Email = "carol.davis@email.com", PhoneNumber = "9876543214", PasswordHash = "$2a$11$hashedpassword5", RoleId = 3, IsActive = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) }
            );

            // Seed Bank Accounts
            modelBuilder.Entity<BankAccount>().HasData(
                new BankAccount { Id = 1, UserId = 3, AccountNumber = "1234567890123456", IFSCCode = "HDFC0001234", BankName = "HDFC Bank", AccountHolderName = "Alice Johnson", AccountType = Models.Enums.AccountType.Savings, VerificationStatus = Models.Enums.VerificationStatus.Verified, IsPrimary = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new BankAccount { Id = 2, UserId = 4, AccountNumber = "2345678901234567", IFSCCode = "ICIC0005678", BankName = "ICICI Bank", AccountHolderName = "Bob Smith", AccountType = Models.Enums.AccountType.Savings, VerificationStatus = Models.Enums.VerificationStatus.Verified, IsPrimary = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new BankAccount { Id = 3, UserId = 5, AccountNumber = "3456789012345678", IFSCCode = "SBIN0009012", BankName = "State Bank of India", AccountHolderName = "Carol Davis", AccountType = Models.Enums.AccountType.Current, VerificationStatus = Models.Enums.VerificationStatus.Verified, IsPrimary = true, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) }
            );

            // Seed Loan Applications
            modelBuilder.Entity<LoanApplication>().HasData(
                new LoanApplication { LoanApplicationId = 1, UserId = 3, LoanTypeId = 1, BankAccountId = 1, RequestedAmount = 500000, TenureMonths = 36, Status = Models.Enums.ApplicationStatus.Approved, AppliedDate = new DateTime(2024, 1, 15), Remarks = "Personal loan for home renovation" },
                new LoanApplication { LoanApplicationId = 2, UserId = 4, LoanTypeId = 2, BankAccountId = 2, RequestedAmount = 2500000, TenureMonths = 180, Status = Models.Enums.ApplicationStatus.Approved, AppliedDate = new DateTime(2024, 1, 20), Remarks = "Home loan for new apartment" },
                new LoanApplication { LoanApplicationId = 3, UserId = 5, LoanTypeId = 3, BankAccountId = 3, RequestedAmount = 800000, TenureMonths = 60, Status = Models.Enums.ApplicationStatus.Pending, AppliedDate = new DateTime(2024, 2, 1), Remarks = "Car loan application under review" }
            );

            // Seed Notifications
            modelBuilder.Entity<Notification>().HasData(
                new Notification { NotificationId = 1, UserId = 3, Message = "Your loan application has been approved", IsRead = true, CreatedAt = new DateTime(2024, 1, 16) },
                new Notification { NotificationId = 2, UserId = 4, Message = "Your home loan has been sanctioned", IsRead = true, CreatedAt = new DateTime(2024, 1, 21) },
                new Notification { NotificationId = 3, UserId = 5, Message = "Please upload required documents", IsRead = false, CreatedAt = new DateTime(2024, 2, 2) },
                new Notification { NotificationId = 4, UserId = 3, Message = "EMI payment due in 3 days", IsRead = false, CreatedAt = new DateTime(2024, 2, 10) }
            );

            // Seed Support Tickets
            modelBuilder.Entity<SupportTicket>().HasData(
                new SupportTicket { TicketId = 1, UserId = 3, Subject = "Query about EMI calculation", Message = "I need clarification on how my EMI is calculated", Status = Models.Enums.TicketStatus.Closed, CreatedAt = new DateTime(2024, 1, 18) },
                new SupportTicket { TicketId = 2, UserId = 4, Subject = "Document upload issue", Message = "Unable to upload bank statement", Status = Models.Enums.TicketStatus.Open, CreatedAt = new DateTime(2024, 2, 5) }
            );

            // Seed Audit Logs
            modelBuilder.Entity<AuditLog>().HasData(
                new AuditLog { LogId = 1, ActionType = "LoanApproved", PerformedBy = 2, Description = "Loan application ID 1 approved by loan officer", ActionDate = new DateTime(2024, 1, 16) },
                new AuditLog { LogId = 2, ActionType = "PaymentReceived", PerformedBy = 1, Description = "EMI payment received for loan ID 1", ActionDate = new DateTime(2024, 2, 15) },
                new AuditLog { LogId = 3, ActionType = "DocumentVerified", PerformedBy = 2, Description = "PAN document verified for application ID 1", ActionDate = new DateTime(2024, 1, 15) }
            );
        }
    }
}
