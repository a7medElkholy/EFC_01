using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using EFC_01.Models;
using Microsoft.EntityFrameworkCore;

namespace EFC_01
{
    public class ApplicationDbContext : DbContext
    {
       


        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           
                
                optionsBuilder.UseSqlServer("Server=.;Database=MyDataBase;Trusted_Connection=True;TrustServerCertificate=True;");
            
        }


        public DbSet<Authors> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
