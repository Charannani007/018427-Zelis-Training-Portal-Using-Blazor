using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainerLibrary.Models
{
    public class ZelisTrainerDBContext : DbContext
    {
        public ZelisTrainerDBContext()
        {
        }
        public ZelisTrainerDBContext(DbContextOptions<ZelisTrainerDBContext> options) : base(options)
        {
        }
        public DbSet<Trainer> Trainer { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source = (localdb)\\MSSQLLocalDB; database = ZelisTrainerDB; integrated security = true");
        }
    }
}
