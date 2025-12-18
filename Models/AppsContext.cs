using System;
using Microsoft.EntityFrameworkCore;
using AppLib.Lib;
using SHE.Models.SHE;

namespace SHE.Models
{
    public class AppsContext : DbContext
    {
        public AppsContext()
        {
        }
        public AppsContext(DbContextOptions<AppsContext> options) : base(options)
        {
            Database.SetCommandTimeout((int)TimeSpan.FromMinutes(5).TotalSeconds);
        }

        #region APPS SETTING

        public DbSet<tbl_m_user> tbl_m_user { get; set; }
        public DbSet<tbl_r_profile> tbl_r_profile { get; set; }
        public DbSet<vw_apps_user_profile> vw_apps_user_profile { get; set; }
        public DbSet<vw_menu> vw_menu { get; set; }
        public DbSet<vw_menuCrossGPID> vw_menuCrossGPID { get; set; }

        #endregion

        public DbSet<vw_dwh_employee> vw_dwh_employee { get; set; }
        public DbSet<vw_dwh_district> vw_dwh_district { get; set; }


        public DbSet<tbl_m_apd> tbl_m_apd { get; set; }
        public DbSet<tbl_m_kurs_dollar> tbl_m_kurs_dollar { get; set; }
        public DbSet<tbl_t_lifetime_apd> tbl_t_lifetime_apd { get; set; }
        public DbSet<vw_apd_lifetime> vw_apd_lifetime { get; set; }
        public DbSet<tbl_r_category_apd> tbl_r_category_apd { get; set; }
        public DbSet<tbl_r_size> tbl_r_size { get; set; }
        public DbSet<tbl_t_permohonan_apd> tbl_t_permohonan_apd { get; set; }
        public DbSet<vw_monitoring_apd_user> vw_monitoring_apd_user { get; set; }
        public DbSet<vw_t_lifetime_apd> vw_t_lifetime_apd { get; set; }
        public DbSet<vw_employee_persis> vw_employee_persis { get; set; }
        public DbSet<vw_revisi_permohonan_apd> vw_revisi_permohonan_apd { get; set; }
        public DbSet<vw_category_user> vw_category_user { get; set; }
        public DbSet<tbl_r_category_user> tbl_r_category_user { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(new LibBaseUrl().getDB_SHEConnectionString());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {   
            // PROPERTY ENUM
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<tbl_t_permohonan_apd>()
                .Property(p => p.color)
                .HasConversion<string>();
            modelBuilder.Entity<tbl_t_permohonan_apd>()
                .Property(p => p.keterangan)
                .HasConversion<string>();
        }

    }
}