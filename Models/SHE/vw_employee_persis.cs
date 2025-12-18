using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("vw_employee_persis")]
    public class vw_employee_persis
    {
        [Key]
        public string? Nrp { get; set; }
        public string? Nama { get; set; }
        public string? Jabatan { get; set; }
        public string? Departemen { get; set; }
        public string? PayGroup { get; set; }
        public string? Company { get; set; }
    }
}