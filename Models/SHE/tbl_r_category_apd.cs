using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("tbl_r_category_apd")]    
    public class tbl_r_category_apd
    {
        [Key]
        public int id_category { get; set; }
        public string category { get; set; }
        public string? desc { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int is_delete { get; set; }
    }   
}