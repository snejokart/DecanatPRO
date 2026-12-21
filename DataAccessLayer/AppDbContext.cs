using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=E:\DecanatPRO\DataAccessLayer\DecanatDB.mdf;Integrated Security=True");
        }
    }
}