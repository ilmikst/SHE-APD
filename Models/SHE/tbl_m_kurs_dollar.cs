using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib.Lib;

namespace SHE.Models.SHE
{
    [Table("tbl_m_kurs_dollar")]    
    public class tbl_m_kurs_dollar
    {
        [Key]
        public int id_kurs_dollar { get; set; }
        public double? kurs { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int is_delete { get; set; }

        public static return_value Update(AppsContext db_she, tbl_m_kurs_dollar stbl_m_kurs_dollar){
            var itbl_m_kurs_dollar = db_she.tbl_m_kurs_dollar.Where(f => f.id_kurs_dollar == stbl_m_kurs_dollar.id_kurs_dollar).FirstOrDefault();

            if (itbl_m_kurs_dollar != null)
            {
                itbl_m_kurs_dollar.kurs = stbl_m_kurs_dollar.kurs;
                itbl_m_kurs_dollar.modified_by = stbl_m_kurs_dollar.modified_by;
                itbl_m_kurs_dollar.modified_date = stbl_m_kurs_dollar.modified_date;

                db_she.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "$Dollar has been Updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "$Dollar Unit has not found!"
                };  
            }

        }

    }
}