using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Documents;
using Microsoft.EntityFrameworkCore;
using WatherApp2.Models;

namespace WatherApp2.Data
{
    public class DataContext : DbContext
    {
        
             public DataContext(DbContextOptions<DataContext> options) : base(options){ }

             public DbSet<User> Users { get; set; }


            
    }
}
