using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib.Lib;

namespace SHE.Models.SHE
{
    [Table("tbl_r_category_user")]    
    public class tbl_r_category_user
    {
        [Key]
        public int id { get; set; }
        public string Nrp { get; set; }
        public int id_category { get; set; }


        public static return_value Update(AppsContext db_she, tbl_r_category_user stbl_r_category_user)
        {
            var itbl_update = db_she.tbl_r_category_user.Where(f => f.Nrp == stbl_r_category_user.Nrp).FirstOrDefault();

            if (itbl_update != null)
            {
                itbl_update.id_category = stbl_r_category_user.id_category;

                db_she.SaveChanges();
                return new return_value()
                {
                    status = true,
                    remarks = "Category has been Updated!"
                };
            }
            else
            {
                tbl_r_category_user itbl_insert = new tbl_r_category_user();

                itbl_insert.Nrp = stbl_r_category_user.Nrp;
                itbl_insert.id_category = stbl_r_category_user.id_category;

                db_she.tbl_r_category_user.Add(itbl_insert);
                db_she.SaveChanges();
                return new return_value()
                {
                    status = true,
                    remarks = "Category Has been added!"
                };
            }
        }

    }
}