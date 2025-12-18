using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AppLib.Lib;
using Kendo.DynamicLinqCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SHE.Models;
using SHE.Models.SHE;

namespace SHE.Controllers
{
    public class TPermohonanApdController : Controller
    {
        string iStrSessNRP, iStrSessNama, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_she;
        private static string baseUrls = new LibBaseUrl().getBaseUrl();
        public TPermohonanApdController(AppsContext ctx_she)
        {
            this.db_she = ctx_she;
        }

        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("islogin")))
            {
                return Redirect(baseUrls + "/Login");
            }

            this.pv_CustLoadSession();

            if (!GeneralClass.IsValidPermission(db_she, 402, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }
            
            var iCategory = db_she.tbl_r_category_apd.ToList();
            var iSize = db_she.tbl_r_size.ToList();
            var iKursDollar = db_she.tbl_m_kurs_dollar.FirstOrDefault();

            ViewBag.keterangan = Enum.GetValues(typeof(tbl_t_permohonan_apd.Keterangan));
            ViewBag.color = Enum.GetValues(typeof(tbl_t_permohonan_apd.Color));
            ViewBag.category = iCategory;
            ViewBag.size = iSize;
            ViewBag.kursDollar = iKursDollar;
            ViewBag.leftmenu = this.loadMenu();

            return View();
        }

        private string loadMenu()
        {
            var iUrls = "";// Startup.urlSetting;
            return new MenuLeftClass().recursiveMenu(db_she, 0, iStrSessGPID, iUrls);
        }

        private void pv_CustLoadSession()
        {
            try
            {
                iStrSessNRP = (string)HttpContext.Session.GetString("nrp");
                iStrSessNama = (string)HttpContext.Session.GetString("nama");
                iStrSessDistrik = (string)HttpContext.Session.GetString("distrik");
                iStrSessGPID = HttpContext.Session.GetString("gpId") == null ? "" : HttpContext.Session.GetString("gpId");
            }
            catch (Exception) { }
        }


        [HttpPost]
        public JsonResult AjaxReadEmployee([FromBody] DataSourceRequest req)
        {
            bool? iBlStatus = false;
            string iStrRemarks = string.Empty;
            this.pv_CustLoadSession();

            try
            {
                if (GeneralClass.IsValidPermission(db_she, 402, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
                {
                    var data = db_she.vw_category_user;
                    return Json(data.ToDataSourceResult(req));
                }
                return Json(new { status = iBlStatus, remarks = iStrRemarks, error = iStrRemarks });
            }
            catch (Exception e)
            {
                return this.Json(new { error = e.ToString(), status = false }); 
            }
        }


        [HttpPost]
        public JsonResult AjaxReadApd([FromBody] DataSourceRequest req)
        {
            bool? iBlStatus = false;
            string iStrRemarks = string.Empty;
            this.pv_CustLoadSession();

            try
            {
                if (GeneralClass.IsValidPermission(db_she, 402, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
                {
                    var data = db_she.tbl_m_apd.Where(f => f.is_delete == 0);
                    return Json(data.ToDataSourceResult(req));
                }
                return Json(new { status = iBlStatus, remarks = iStrRemarks, error = iStrRemarks });
            }
            catch (Exception e)
            {
                return this.Json(new { error = e.ToString(), status = false });
            }
        }


        [HttpPost]
        public JsonResult AjaxInsert([FromBody] tbl_t_permohonan_apd sParam)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();


            try
            {
                if (!GeneralClass.IsValidPermission(db_she, 402, iStrSessGPID, GeneralClass.Action.Insert, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }

                sParam.is_delete = 0;
                sParam.created_by = iStrSessNRP;
                sParam.created_date = DateTime.Now;
                sParam.modified_by = iStrSessNRP;
                sParam.modified_date = DateTime.Now;
                var returnValue = tbl_t_permohonan_apd.Insert(db_she, sParam);
                return Json(new { returnValue.status, returnValue.remarks });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            } 

        }


        [HttpPost]
        public JsonResult AjaxCheckApdUser([FromBody] CheckApdUser_class sCheckApd)
        {
            bool? iBlStatus = false;
            string iStrRemarks = string.Empty;
            this.pv_CustLoadSession();

            try
            {
                if (GeneralClass.IsValidPermission(db_she, 402, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
                {
                    var iData = db_she.vw_monitoring_apd_user.Where(f => f.nrp == sCheckApd.nrp && f.id_apd == sCheckApd.id_apd).OrderByDescending(f => f.date).Take(1).FirstOrDefault();
                    return Json(new {data = iData });
                }
                return Json(new { status = iBlStatus, remarks = iStrRemarks, error = iStrRemarks });
            }
            catch (Exception e)
            {
                return this.Json(new { error = e.ToString(), status = false });
            }
        }
        

        public class CheckApdUser_class{
            public string nrp { get; set; }
            public int id_apd { get; set; }
        }


    }
}