using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace daz4
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; } 
        public DbSet<Movie> Movies { get; set; }

        private readonly string _connectionString;

        public AppDbContext()
        {
            var config = new ConfigurationBuilder().AddJsonFile("appconfig.json").Build(); 
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(_connectionString); 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(b =>
            {
                b.HasIndex(u => u.Username).IsUnique(); 
                b.HasIndex(u => u.Email).IsUnique();

                b.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_User_Username", "Username <> ''");
                    t.HasCheckConstraint("CK_User_Email", "[Email] LIKE '%@%'");
                });
            });

            modelBuilder.Entity<Movie>(b =>
            {
                b.Property(m => m.Title).IsRequired().HasMaxLength(50);
                b.Property(m => m.DateAdded).HasDefaultValueSql("CURRENT_TIMESTAMP"); 

                b.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Movie_Title", "Title <> ''");
                    t.HasCheckConstraint("CK_Movie_ReleaseYear", "ReleaseYear > 0");
                });

                b.HasOne(m => m.User)
                 .WithMany(u => u.AddedMovies)
                 .HasForeignKey(m => m.UserId);
            });
        }
    }
}
