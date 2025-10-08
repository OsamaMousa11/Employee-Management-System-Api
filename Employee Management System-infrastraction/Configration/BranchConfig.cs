using Employee_Management_System_Core.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_infrastraction.Configration
{
    public class BranchConfig : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever();
            builder.Property(e => e.name).HasMaxLength(20);

            builder.HasOne(e => e.Department).WithMany(d => d.Branches).HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);



        }
    }
}
