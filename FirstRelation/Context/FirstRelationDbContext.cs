using FirstRelation.Entity;
using Microsoft.EntityFrameworkCore;

namespace FirstRelation.Context
{
    public class FirstRelationDbContext
    {
        public DbSet<UserEntity> Users { get; set; }

        public DbSet<PostEntity> Posts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=FirstDb;Trusted_Connection=True;TrustServerCertificate=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //İlişkiler
            modelBuilder.Entity<PostEntity>()
                .HasOne(p => p.User) 
                .WithMany(u => u.Posts) 
                .HasForeignKey(p => p.UserId); 
        }
    }
}
