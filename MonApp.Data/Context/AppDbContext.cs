using Microsoft.EntityFrameworkCore;
using MonApp.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonApp.Data.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<ClassifieurKNN> Classifieurs { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Graine> Graines{ get; set; }
        public DbSet<Experience> Experiences { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=MonAppDb;Trusted_Connection=True;");
        }
    }
}
