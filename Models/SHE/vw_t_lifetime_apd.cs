using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("vw_t_lifetime_apd")]
    public class vw_t_lifetime_apd
    {
        [Key]
        public int id { get; set; }
        public int lifetime_month { get; set; }
        public string name_apd { get; set; }
        public string category { get; set; }
        public int is_delete { get; set; }
    }
}