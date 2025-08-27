using CrudTest.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudTest.API.Context
{
    public class AppDbContext : DbContext
    {
        #region ctor


        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        #endregion

        #region dbsets

        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasQueryFilter(a => !a.IsDelete);
            modelBuilder.Entity<Category>().HasQueryFilter(a => !a.IsDelete);
            base.OnModelCreating(modelBuilder);
        }
    }
}
