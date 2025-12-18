using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("vw_apps_user_profile", Schema = "apps")]
    public class vw_apps_user_profile
    {
        [Key]
        public string? pid { get; set; }
        public string? nrp { get; set; }
        public string? name { get; set; }
        public string? distrik { get; set; }
        public string? dept_code { get; set; }
        public string? dept_desc { get; set; }
        public string? gp_id { get; set; }
        public string? deskripsi { get; set; }
    }
}