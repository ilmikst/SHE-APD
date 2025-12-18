using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("tbl_r_profile", Schema = "apps")]
    public class tbl_r_profile
    {
        [Key]
        public string? gp_id { get; set; }
        public string? deskripsi { get; set; }
    }
}