using ConsoleApp35.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp35.context
{
   public class contextclass:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
         optionsBuilder.UseSqlServer("server=.;database=Test;Trusted_Connection = true;trustServerCertificate=true");
        }
        #region tph
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<fulltimeemp>().HasBaseType<Employee>();
            //modelBuilder.Entity<parttimemp>().HasBaseType<Employee>();
            /////=========================================================================
            //modelBuilder.Entity<Employee>().HasDiscriminator<string>("emptype")
            //    .HasValue<fulltimeemp>("ft")
            //    .HasValue<parttimemp>("pt");
            ////=======================================================================================
            // modelBuilder.Entity<fulltimeemp>().ToTable("FullTimeEmployees");
            //modelBuilder.Entity<parttimemp>().ToTable("PartTimeEmployees");
        }
        #region tph
        // public DbSet<Employee> employees { get; set; }

        #endregion
        #endregion
        #region tpc
        //public DbSet<fulltimeemp> fulltimes { get; set; }

        //public DbSet<parttimemp> partemps { get; set; }
        #endregion
        #region tpt
        //public DbSet<Employee> Employees { get; set; }
        //public DbSet<fulltimeemp> fulltimes { get; set; }

        //public DbSet<parttimemp> partemps { get; set; }
        #endregion

    }
}
