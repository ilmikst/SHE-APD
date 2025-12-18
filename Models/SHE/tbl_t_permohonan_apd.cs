using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using AppLib.Lib;

namespace SHE.Models.SHE
{
    [Table("tbl_t_permohonan_apd")]
    public class tbl_t_permohonan_apd
    {
        [Key]
        public string pid { get; set; }
        public int id_apd { get; set; }
        public int? id_category { get; set; }
        public double harga { get; set; }
        public double? kurs_dollar { get; set; }
        public double? beban_potongan { get; set; }
        public string nrp { get; set; }
        public string? employee_name { get; set; }
        public string? size { get; set; }
        public Color color { get; set; }
        public Keterangan keterangan { get; set; }
        public string? desc { get; set; }
        public DateTime? date { get; set; }
        public int? lifetime_month { get; set; }
        public int? masa_pakai { get; set; }
        public DateTime? created_date { get; set; }
        public string? created_by { get; set; }
        public string? modified_by { get; set; }
        public DateTime modified_date { get; set; }
        public int is_delete { get; set; }

        public enum Keterangan
        {
            Rusak,
            Baru,
            Hilang,
            MasaWaktu
        }

        public enum Color
        {
            Putih,
            Orange,
            Biru,
            Kuning,
            Hijau,
            Merah,
            Hitam,
            Others
        }


        public static return_value Insert(AppsContext db_she, tbl_t_permohonan_apd stbl_t_permohonan_apd){
            tbl_t_permohonan_apd itbl_t_permohonan_apd = new tbl_t_permohonan_apd();

            itbl_t_permohonan_apd.pid = Guid.NewGuid().ToString();;
            itbl_t_permohonan_apd.id_apd = stbl_t_permohonan_apd.id_apd;
            itbl_t_permohonan_apd.harga = stbl_t_permohonan_apd.harga;
            itbl_t_permohonan_apd.kurs_dollar = stbl_t_permohonan_apd.kurs_dollar;
            itbl_t_permohonan_apd.beban_potongan = stbl_t_permohonan_apd.beban_potongan;
            itbl_t_permohonan_apd.nrp = stbl_t_permohonan_apd.nrp;
            itbl_t_permohonan_apd.employee_name = stbl_t_permohonan_apd.employee_name;
            itbl_t_permohonan_apd.id_category = stbl_t_permohonan_apd.id_category;
            itbl_t_permohonan_apd.size = stbl_t_permohonan_apd.size;
            itbl_t_permohonan_apd.color = stbl_t_permohonan_apd.color;
            itbl_t_permohonan_apd.keterangan = stbl_t_permohonan_apd.keterangan;
            itbl_t_permohonan_apd.desc = stbl_t_permohonan_apd.desc;
            itbl_t_permohonan_apd.date = stbl_t_permohonan_apd.date;
            itbl_t_permohonan_apd.lifetime_month = stbl_t_permohonan_apd.lifetime_month;
            itbl_t_permohonan_apd.masa_pakai = stbl_t_permohonan_apd.masa_pakai;
            itbl_t_permohonan_apd.created_by = stbl_t_permohonan_apd.created_by;
            itbl_t_permohonan_apd.created_date = stbl_t_permohonan_apd.created_date;
            itbl_t_permohonan_apd.modified_by = stbl_t_permohonan_apd.modified_by;
            itbl_t_permohonan_apd.modified_date = stbl_t_permohonan_apd.modified_date;
            itbl_t_permohonan_apd.is_delete = stbl_t_permohonan_apd.is_delete;

            db_she.tbl_t_permohonan_apd.Add(itbl_t_permohonan_apd);

            db_she.SaveChanges();

            return new return_value(){
                status = true, 
                remarks = "Permohonan APD has been Added!"
            };
        }


        public static return_value Update(AppsContext db_she, tbl_t_permohonan_apd stbl_t_permohonan_apd){
            var itbl_t_permohonan_apd = db_she.tbl_t_permohonan_apd.Where(f => f.id_apd == stbl_t_permohonan_apd.id_apd).FirstOrDefault();

            if (itbl_t_permohonan_apd != null)
            {
                itbl_t_permohonan_apd.harga = stbl_t_permohonan_apd.harga;
                itbl_t_permohonan_apd.kurs_dollar = stbl_t_permohonan_apd.kurs_dollar;
                itbl_t_permohonan_apd.desc = stbl_t_permohonan_apd.desc;
                itbl_t_permohonan_apd.modified_by = stbl_t_permohonan_apd.modified_by;
                itbl_t_permohonan_apd.modified_date = stbl_t_permohonan_apd.modified_date;

                db_she.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Permohonan APD has been Updated!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Data Permohonan APD has not found!"
                };  
            }

        }


        public static return_value Delete(AppsContext db_she, tbl_t_permohonan_apd stbl_t_permohonan_apd){          
            var itbl_t_permohonan_apd = db_she.tbl_t_permohonan_apd.Where(f => f.pid == stbl_t_permohonan_apd.pid).FirstOrDefault();

            if (itbl_t_permohonan_apd != null)
            {
                itbl_t_permohonan_apd.is_delete = stbl_t_permohonan_apd.is_delete;

                db_she.SaveChanges();
                return new return_value(){
                    status = true, 
                    remarks = "Permohonan APD has been Deleted!"
                };                
            }else{
                return new return_value(){
                    status = false, 
                    remarks = "Permohonan Data APD has not found!"
                };  
            }
        }

        

    }
}