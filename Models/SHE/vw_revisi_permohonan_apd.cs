using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("vw_revisi_permohonan_apd")]
    public class vw_revisi_permohonan_apd
    {
        [Key]
        public string pid { get; set; }
        public string nrp { get; set; }
        public string? employee_name { get; set; }
        public int id_apd { get; set; }
        public string name_apd { get; set; }
        public int? id_category { get; set; }
        public string category { get; set; }
        public double harga { get; set; }
        public double? kurs_dollar { get; set; }
        public string? keterangan { get; set; }
        public string? desc { get; set; }
        public DateTime date { get; set; }
        public int is_delete { get; set; }
    }
}