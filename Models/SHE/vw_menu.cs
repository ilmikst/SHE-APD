using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("vw_menu", Schema = "apps")]
    public class vw_menu
    {
        [Key]
        public string pid { get; set; }
        public Int64? primer { get; set; }
        public int? id { get; set; }
        public string? menu { get; set; }
        public int? menu_link { get; set; }
        public string? link { get; set; }
        public int? urutan { get; set; }
        public string? gp_id { get; set; }
        public string? deskripsi { get; set; }
        public string? permission { get; set; }
        public bool? a { get; set; }
        public bool? d { get; set; }
        public bool? e { get; set; }
        public bool? r { get; set; }
        public string? style_class { get; set; }
    }
}