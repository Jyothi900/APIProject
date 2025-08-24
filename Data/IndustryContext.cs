using APIProject.Models;
using APIProject.Models.APIProject.Models;
using Microsoft.EntityFrameworkCore;

namespace APIProject.Data
{
    public class IndustryContext : DbContext
    {
        public IndustryContext(DbContextOptions<IndustryContext> options) : base(options) { }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Industry> Industries { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<CompanyIndustry> CompanyIndustries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Company
            modelBuilder.Entity<Company>(entity =>
            {
                entity.HasKey(c => c.CompanyId);

                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(c => c.RegistrationNumber)
                      .HasMaxLength(10);

                entity.Property(c => c.Headquarters)
                      .HasMaxLength(20);

                entity.Property(c => c.FoundedYear);

                entity.Property(c => c.Revenue)
                      .HasColumnType("decimal(18,2)");
            });

            // Employee
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.EmployeeId);

                entity.Property(e => e.EmpName)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(e => e.Email)
                      .HasMaxLength(15);

                entity.Property(e => e.Salary)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Company)
                      .WithMany(c => c.Employees)
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Industry
            modelBuilder.Entity<Industry>(entity =>
            {
                entity.HasKey(i => i.IndustryId);

                entity.Property(i => i.Name)
                      .IsRequired()
                      .HasMaxLength(15);

                entity.Property(i => i.Description)
                      .HasMaxLength(25);
            });


            // Many-to-Many
            modelBuilder.Entity<CompanyIndustry>()
         .ToTable("CompanyIndustry") 
         .HasKey(ci => new { ci.CompanyId, ci.IndustryId });

            modelBuilder.Entity<CompanyIndustry>()
                .HasOne(ci => ci.Company)
                .WithMany(c => c.CompanyIndustries)   
                .HasForeignKey(ci => ci.CompanyId);

            modelBuilder.Entity<CompanyIndustry>()
                .HasOne(ci => ci.Industry)
                .WithMany(i => i.CompanyIndustries)  
                .HasForeignKey(ci => ci.IndustryId);



        }
    }
            
}

 