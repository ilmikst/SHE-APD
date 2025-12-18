using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("vw_monitoring_apd_user")]
    public class vw_monitoring_apd_user
    {
        [Key]
        public string pid { get; set; }
        public string nrp { get; set; }
        public string? employee_name { get; set; }
        public int id_apd { get; set; }
        public string? name_apd { get; set; }
        public string? code_apd { get; set; }
        public int? id_category { get; set; }
        public string? category { get; set; }
        public double harga { get; set; }
        public double? kurs_dollar { get; set; }
        public string? size { get; set; }
        public string? color { get; set; }
        public string? keterangan { get; set; }
        public string? desc { get; set; }
        public DateTime? date { get; set; }
        public int? lifetime_month { get; set; }
        public DateTime? expired_date { get; set; }
        public int is_expired { get; set; }
        public int? masa_pakai { get; set; }
        public int is_delete { get; set; }
    }
}