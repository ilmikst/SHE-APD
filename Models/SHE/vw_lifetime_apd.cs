using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("vw_apd_lifetime")]
    public class vw_apd_lifetime
    {
        [Key]
        public int id_apd { get; set; }
        public string name_apd { get; set; }
        public string code_apd { get; set; }
        public double? harga { get; set; }
        public string? desc { get; set; }
        public int? id_category { get; set; }
        public string? category { get; set; }
        public int? lifetime_month { get; set; }
    }
}