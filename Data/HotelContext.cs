using Microsoft.EntityFrameworkCore;
using Hotel_1.Models;

namespace Hotel_1.Data
{
    public class HotelContext : DbContext
    {
        public HotelContext(DbContextOptions<HotelContext> options)
            : base(options)
        {
        }

        public DbSet<RoomCategory> RoomCategories { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Stay> Stays { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RoomCategory>(entity =>
            {
                entity.HasKey(x => x.CategoryId);
                entity.Property(x => x.Name).HasMaxLength(255).IsRequired();
                entity.Property(x => x.PricePerNight).HasPrecision(10, 2);
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasKey(x => x.RoomId);
                entity.Property(x => x.RoomNumber).HasMaxLength(10).IsRequired();

                entity.HasOne<RoomCategory>()
                    .WithMany()
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Guest>(entity =>
            {
                entity.HasKey(x => x.GuestId);
                entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
                entity.Property(x => x.PassportNumber).HasMaxLength(20).IsRequired();
                entity.Property(x => x.Phone).HasMaxLength(20).IsRequired();
            });

            modelBuilder.Entity<Stay>(entity =>
            {
                entity.HasKey(x => x.StayId);

                entity.Property(x => x.CheckInDate).HasColumnType("date");
                entity.Property(x => x.CheckOutDate).HasColumnType("date");
                entity.Property(x => x.TotalSum).HasPrecision(10, 2);

                entity.HasOne<Guest>()
                    .WithMany()
                    .HasForeignKey(x => x.GuestId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Room>()
                    .WithMany()
                    .HasForeignKey(x => x.RoomId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}