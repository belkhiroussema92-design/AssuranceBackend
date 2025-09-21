using System.Collections.Generic;
using AssuranceBackend.Entities;
using Microsoft.EntityFrameworkCore;


public class DBContext : DbContext
{
    public DbSet<User> Users { get; set; }
   

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
               @"Server=localhost\AstreeSqlExpress;Database=Astree;Trusted_Connection=True;ConnectRetryCount=0;TrustServerCertificate=True");
    }
}
