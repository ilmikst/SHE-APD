using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("vw_category_user")]
    public class vw_category_user
    {
        [Key]
        public string? Nrp { get; set; }
        public int? id_category { get; set; }
        public string? category { get; set; }
        public string? desc { get; set; }
        public string? Nama { get; set; }
        public string? Jabatan { get; set; }
        public string? Departemen { get; set; }
        public string? PayGroup { get; set; }
        public string? Company { get; set; }
    }
}