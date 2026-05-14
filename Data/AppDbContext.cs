using ExamWeb_ThachHien.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamWeb_ThachHien.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext
            (DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<DiaNhac> DiaNhacs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DiaNhac>().HasData(

                new DiaNhac
                {
                    MaDia = 1,
                    TenDia = "Noi Nay Co Anh",
                    CaSi = "Son Tung",
                    GiaBan = 150000,
                    SoLuong = 10,
                    TrongNuoc = true
                },

                new DiaNhac
                {
                    MaDia = 2,
                    TenDia = "Perfect",
                    CaSi = "Ed Sheeran",
                    GiaBan = 200000,
                    SoLuong = 15,
                    TrongNuoc = false
                },

                new DiaNhac
                {
                    MaDia = 3,
                    TenDia = "Hay Trao Cho Anh",
                    CaSi = "Son Tung",
                    GiaBan = 180000,
                    SoLuong = 12,
                    TrongNuoc = true
                },

                new DiaNhac
                {
                    MaDia = 4,
                    TenDia = "Shape Of You",
                    CaSi = "Ed Sheeran",
                    GiaBan = 250000,
                    SoLuong = 20,
                    TrongNuoc = false
                },

                new DiaNhac
                {
                    MaDia = 5,
                    TenDia = "Lac Troi",
                    CaSi = "Son Tung",
                    GiaBan = 170000,
                    SoLuong = 8,
                    TrongNuoc = true
                }

            );
        }
    }
}