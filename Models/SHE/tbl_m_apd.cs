using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib.Lib;

namespace SHE.Models.SHE
{
    [Table("tbl_m_apd")]    
    public class tbl_m_apd
    {
        [Key]
        public int id_apd { get; set; }
        public string? name_apd { get; set; }
        public string? code_apd { get; set; }
        public double? harga { get; set; }
        public string? desc { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? modified_by { get; set; }
        public DateTime? modified_date { get; set; }
        public int? is_delete { get; set; }


        public static return_value Insert(AppsContext db_she, tbl_m_apd stbl_m_apd){
            tbl_m_apd itbl_m_apd = new tbl_m_apd();

            itbl_m_apd.name_apd = stbl_m_apd.name_apd;
            itbl_m_apd.code_apd = stbl_m_apd.code_apd;
            itbl_m_apd.harga = stbl_m_apd.harga;
            itbl_m_apd.desc = stbl_m_apd.desc;
            itbl_m_apd.created_by = stbl_m_apd.created_by;
            itbl_m_apd.created_date = stbl_m_apd.created_date;
            itbl_m_apd.modified_by = stbl_m_apd.modified_by;
            itbl_m_apd.modified_date = stbl_m_apd.modified_date;
            itbl_m_apd.is_delete = stbl_m_apd.is_delete;

            db_she.tbl_m_apd.Add(itbl_m_apd);

            db_she.SaveChanges();

            return new return_value(){
                status = true, 
                remarks = "APD has been Added!"
            };
        }


        public static return_value Update(AppsContext db_she, tbl_m_apd stbl_m_apd){
            var itbl_m_apd = db_she.tbl_m_apd.Where(f => f.id_apd == stbl_m_apd.id_apd).FirstOrDefault();

            if (itbl_m_apd != null)
            {
                itbl_m_apd.name_apd = stbl_m_apd.name_apd;
                itbl_m_apd.code_apd = stbl_m_apd.code_apd;
                itbl_m_apd.harga = stbl_m_apd.harga;
                itbl_m_apd.desc = stbl_m_apd.desc;
                itbl_m_apd.modified_by = stbl_m_apd.modified_by;
                itbl_m_apd.modified_date = stbl_m_apd.modified_date;

                db_she.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "APD has been Updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Unit has not found!"
                };  
            }

        }



        public static return_value Delete(AppsContext db_she, tbl_m_apd stbl_m_apd){          
            var itbl_m_apd = db_she.tbl_m_apd.Where(f => f.id_apd == stbl_m_apd.id_apd).FirstOrDefault();

            if (itbl_m_apd != null)
            {
                itbl_m_apd.is_delete = stbl_m_apd.is_delete;

                db_she.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "APD has been Deleted!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data APD has not found!"
                };  
            }
        }


    }



}