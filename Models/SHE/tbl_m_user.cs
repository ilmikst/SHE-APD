using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("tbl_m_user", Schema = "apps")]
    public class tbl_m_user
    {
        [Key]
        public string pid { get; set; }
        public string? gp { get; set; }
        public string? nrp { get; set; }
        public string? distrik { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_delete { get; set; }
    }
}