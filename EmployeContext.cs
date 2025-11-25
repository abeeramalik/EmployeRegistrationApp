using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace EmployeRegistrationApp
{
    public class EmployeContext : DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = (localdb)\\ProjectModels; Database = EmployeeDB; Trusted_Connection=True; ");
        }

        public DbSet<Employe> employees { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employe>()
    .Property(e => e.EmployeId)
    .ValueGeneratedNever();   // No Identity Auto-Increment

            base.OnModelCreating(modelBuilder);

        }

    }

}

