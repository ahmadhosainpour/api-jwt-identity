using DotNetAuth.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DotNetAuth.Infrastructure.Context
{
    public class ApplicationDbContext : IdentityDbContext
    {




        public DbSet<ApplicationUser> Users { get; set; }
  
        public ApplicationDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)  //data seeding
        {
            base.OnModelCreating(modelBuilder);

        }
    }
}
