using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DataAccessLayer.Data
{
    public sealed class DBContext : DbContext
    {
        public DBContext() { }

        public DBContext(DbContextOptions<DBContext> options)
            : base(options) { }

        // Các DbSet tương ứng với các bảng trong DB
        public DbSet<Customer> Customer { get; set; }
        public DbSet<RoomType> RoomType { get; set; }
        public DbSet<RoomInformation> RoomInformation { get; set; }
        public DbSet<BookingReservation> BookingReservation { get; set; }
        public DbSet<BookingDetail> BookingDetail { get; set; }

        // Cấu hình chuỗi kết nối
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(DBConfig.GetConnectionString());
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Customer ---
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customer");
                entity.HasKey(e => e.CustomerID);

                entity.Property(e => e.CustomerFullName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.EmailAddress)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            // --- RoomType ---
            modelBuilder.Entity<RoomType>(entity =>
            {
                entity.ToTable("RoomType");
                entity.HasKey(e => e.RoomTypeID);

                entity.Property(e => e.RoomTypeName)
                      .IsRequired()
                      .HasMaxLength(50);
            });

            // --- RoomInformation ---
            modelBuilder.Entity<RoomInformation>(entity =>
            {
                entity.ToTable("RoomInformation");
                entity.HasKey(e => e.RoomID);

                entity.Property(e => e.RoomDetailDescription)
                      .HasMaxLength(255);

                entity.Property(e => e.RoomPricePerDay)
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                // Quan hệ: 1 RoomType - nhiều RoomInformation
                entity.HasOne(r => r.RoomType)
                      .WithMany(rt => rt.RoomInformations)
                      .HasForeignKey(r => r.RoomTypeID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // --- BookingReservation ---
            modelBuilder.Entity<BookingReservation>(entity =>
            {
                entity.ToTable("BookingReservation");
                entity.HasKey(e => e.BookingReservationID);

                entity.Property(e => e.BookingReservationID)
                      .ValueGeneratedNever(); // Không identity theo script

                entity.Property(e => e.BookingDate)
                      .HasColumnType("date");

                entity.Property(e => e.TotalPrice)
                      .HasColumnType("money");

                entity.HasOne(br => br.Customer)
                      .WithMany(c => c.BookingReservations)
                      .HasForeignKey(br => br.CustomerID)
                      .OnDelete(DeleteBehavior.Cascade); // Theo SQL
            });

            // --- BookingDetail ---
            modelBuilder.Entity<BookingDetail>(entity =>
            {
                entity.ToTable("BookingDetail");
                // Composite key
                entity.HasKey(e => new { e.BookingReservationID, e.RoomID });

                entity.Property(e => e.StartDate).IsRequired();
                entity.Property(e => e.EndDate).IsRequired();

                // Quan hệ: 1 BookingReservation - nhiều BookingDetail
                entity.HasOne(bd => bd.BookingReservation)
                      .WithMany(br => br.BookingDetails)
                      .HasForeignKey(bd => bd.BookingReservationID)
                      .OnDelete(DeleteBehavior.Cascade);

                // Quan hệ: 1 RoomInformation - nhiều BookingDetail
                entity.HasOne(bd => bd.RoomInformation)
                      .WithMany(r => r.BookingDetails)
                      .HasForeignKey(bd => bd.RoomID)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
