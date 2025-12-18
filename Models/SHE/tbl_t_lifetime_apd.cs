using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib.Lib;

namespace SHE.Models.SHE
{
    [Table("tbl_t_lifetime_apd")]
    public class tbl_t_lifetime_apd
    {
        [Key]
        public int id { get; set; }
        public int? id_apd { get; set; }
        public int? lifetime_month { get; set; }
        public int? id_category { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_delete { get; set; }

        public static return_value Insert(AppsContext db_she, tbl_t_lifetime_apd stbl_t_lifetime_apd){
            tbl_t_lifetime_apd itbl_t_lifetime_apd = new tbl_t_lifetime_apd();

            itbl_t_lifetime_apd.id_apd = stbl_t_lifetime_apd.id_apd;
            itbl_t_lifetime_apd.lifetime_month = stbl_t_lifetime_apd.lifetime_month;
            itbl_t_lifetime_apd.id_category = stbl_t_lifetime_apd.id_category;
            itbl_t_lifetime_apd.created_by = stbl_t_lifetime_apd.created_by;
            itbl_t_lifetime_apd.created_date = stbl_t_lifetime_apd.created_date;
            itbl_t_lifetime_apd.modified_by = stbl_t_lifetime_apd.modified_by;
            itbl_t_lifetime_apd.modified_date = stbl_t_lifetime_apd.modified_date;
            itbl_t_lifetime_apd.is_delete = stbl_t_lifetime_apd.is_delete;

            db_she.tbl_t_lifetime_apd.Add(itbl_t_lifetime_apd);

            db_she.SaveChanges();

            return new return_value(){
                status = true, 
                remarks = "APD has been Added!"
            };
        }


        public static return_value Update(AppsContext db_she, tbl_t_lifetime_apd stbl_t_lifetime_apd){
            var itbl_t_lifetime_apd = db_she.tbl_t_lifetime_apd.Where(f => f.id == stbl_t_lifetime_apd.id).FirstOrDefault();

            if (itbl_t_lifetime_apd != null)
            {
                itbl_t_lifetime_apd.lifetime_month = stbl_t_lifetime_apd.lifetime_month;
                itbl_t_lifetime_apd.modified_by = stbl_t_lifetime_apd.modified_by;
                itbl_t_lifetime_apd.modified_date = stbl_t_lifetime_apd.modified_date;

                db_she.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Lifetime APD has been Updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Lifetime APD Unit has not found!"
                };  
            }

        }


        public static return_value Delete(AppsContext db_she, tbl_t_lifetime_apd stbl_t_lifetime_apd){          
            var itbl_t_lifetime_apd = db_she.tbl_t_lifetime_apd.Where(f => f.id == stbl_t_lifetime_apd.id).FirstOrDefault();

            if (itbl_t_lifetime_apd != null)
            {
                itbl_t_lifetime_apd.is_delete = stbl_t_lifetime_apd.is_delete;

                db_she.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Lifetime APD has been Deleted!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Lifetime APD has not found!"
                };  
            }
        }


    }
}