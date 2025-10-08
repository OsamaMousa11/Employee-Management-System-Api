using Employee_Management_System_Core.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee_Management_System_infrastraction.Configration
{
    public class EmployeeConfig : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        { 
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever();
            builder.Property(e => e.name).HasMaxLength(20);
            builder.Property(e => e.CivilId).HasMaxLength(20);
            builder.Property(e => e.FileNumber).HasMaxLength(20);
            builder.Property(e => e.FullName).HasMaxLength(100);
            builder.Property(e => e.JobName).HasMaxLength(100);
            builder.Property(e => e.Address).HasMaxLength(200);
            builder.Property(e => e.Salary).HasColumnType("decimal(18,2)");
            builder.Property(e => e.Telephone).HasMaxLength(15);
            builder.Property(e => e.Photo).HasMaxLength(200);
            builder.Property(e => e.Other).HasMaxLength(500);

            builder.HasOne(e => e.GeneralDepartment)
                   .WithMany(gd => gd.Employees)
                   .HasForeignKey(e => e.GeneralDepartmentId);


            builder.HasOne(e => e.Town)
                   .WithMany(t => t.Employees)
                   .HasForeignKey(e => e.TownId);

            builder.HasOne(e => e.Department)
                   .WithMany(d => d.Employees)
                   .HasForeignKey(e => e.DepartmentId);
                   

            builder.HasOne(e => e.Branch).WithMany(e => e.Employees).HasForeignKey(e => e.BranchId);
                   




            builder.ToTable("Employees");   
        }
    }
}
