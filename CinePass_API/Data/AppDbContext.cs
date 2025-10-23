using CinePass_API.Models;
using Microsoft.EntityFrameworkCore;

namespace CinePass_API.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options)
        {

        }     

        public virtual DbSet<Orders> Orders { get; set; }
        public virtual DbSet<Genders> Genders { get; set; }
        public virtual DbSet<Genres> Genres { get; set; }   
        public virtual DbSet<Halls> Halls { get; set; }
        public virtual DbSet<MovieGenres> MovieGenre { get; set; }
        public virtual DbSet<Roles> Roles { get; set; }
        public virtual DbSet<Seats> Seats { get; set; }
        public virtual DbSet<Showtimes> Showtimes { get; set; }
        public virtual DbSet<Tickets> Tickets { get; set; }
        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<Movies> Movies { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MovieGenres>().HasKey(mg => new { mg.movieID, mg.genreID });
            modelBuilder.Entity<Roles>().HasKey(r => r.roleID);          
            modelBuilder.Entity<Genders>().HasKey(g => g.genderID);  
            modelBuilder.Entity<Movies>().HasKey(m => m.movieID);
            modelBuilder.Entity<Genres>().HasKey(g => g.genreID);
            modelBuilder.Entity<Halls>().HasKey(h => h.hall_ID1);
            modelBuilder.Entity<Seats>().HasKey(s => s.seatID);
            modelBuilder.Entity<Showtimes>().HasKey(s => s.showtimeID);
            modelBuilder.Entity<Tickets>().HasKey(t => t.ticketGUID);
            modelBuilder.Entity<Users>().HasKey(u => u.userGUID);

            modelBuilder.Entity<Roles>().HasMany(r => r.Users).
                WithOne(u => u.role).HasForeignKey(u => u.roleID);

            modelBuilder.Entity<Seats>().HasOne(s => s.Hall).
                WithMany(h => h.Seats).HasForeignKey(s => s.hall_ID1).HasPrincipalKey(h => h.hall_ID1);

            modelBuilder.Entity<Users>().HasOne(u => u.gender).
               WithMany(g => g.Users).HasForeignKey(u => u.genderID);

            modelBuilder.Entity<Movies>().HasMany(m =>m.MovieGenres).
                WithOne(mg => mg.Movie).HasForeignKey(mg => mg.movieID);

            modelBuilder.Entity<Genres>().HasMany(g => g.MovieGenres).
                WithOne(mg => mg.Genre).HasForeignKey(mg => mg.genreID);

            modelBuilder.Entity<Showtimes>().HasOne(s => s.Movie).
                WithMany(m => m.Showtimes).HasForeignKey(s => s.movieID);

            modelBuilder.Entity<Showtimes>().HasOne(s => s.Hall).
                WithMany(h => h.Showtimes).HasForeignKey(s => s.hall_ID1);

            modelBuilder.Entity<Users>().HasMany(u => u.Tickets).
                WithOne(t => t.User).HasForeignKey(t => t.userGUID);
            modelBuilder.Entity<Showtimes>().HasOne(s => s.Movie).WithMany(m => m.Showtimes)
    .HasForeignKey(s => s.movieID)
    .OnDelete(DeleteBehavior.Cascade);

            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
        .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Cascade;
            }


        }
    }
}
