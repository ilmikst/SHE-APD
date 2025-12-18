using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using AppLib.Lib;
using Kendo.DynamicLinqCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SHE.Models;
using SHE.Models.SHE;

namespace SHE.Controllers
{
    public class TLifetimeApdController : Controller
    {
        string iStrSessNRP, iStrSessNama, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_she;
        private static string baseUrls = new LibBaseUrl().getBaseUrl();
        public TLifetimeApdController(AppsContext ctx_she)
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

            if (!GeneralClass.IsValidPermission(db_she, 303, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }


            ViewBag.apd = db_she.tbl_m_apd.Where(f => f.is_delete == 0).OrderBy(f => f.name_apd);
            ViewBag.category = db_she.tbl_r_category_apd.Where(f => f.is_delete == 0);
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
        public JsonResult AjaxRead([FromBody] DataSourceRequest req)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {
                var data = db_she.vw_t_lifetime_apd.Where(f => f.is_delete == 0).OrderBy(f => f.name_apd);
                return Json(data.ToDataSourceResult(req));
            }
            catch (Exception ex)
            {
                return Json(new { status = false, Total = 0, Data = JsonConvert.DeserializeObject("[]"), remarks = ex.Message.ToString() });
            }
        }


        [HttpPost]
        public JsonResult AjaxInsert([FromBody] tbl_t_lifetime_apd sParam)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {
                if (!GeneralClass.IsValidPermission(db_she, 303, iStrSessGPID, GeneralClass.Action.Insert, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }

                var data = db_she.tbl_t_lifetime_apd.Where(f => f.id_apd == sParam.id_apd && f.id_category == sParam.id_category && f.is_delete == 0).FirstOrDefault();

                if (data == null)
                {
                    sParam.is_delete = 0;
                    sParam.created_by = iStrSessNRP;
                    sParam.created_date = DateTime.Now;
                    var returnValue = tbl_t_lifetime_apd.Insert(db_she, sParam);
                    return Json(new { returnValue.status, returnValue.remarks });                        
                }else{
                    return Json(new { status = false});
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            } 

        }
        

        [HttpPost]
        public JsonResult AjaxUpdate([FromBody] tbl_t_lifetime_apd sParam)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {
                if (!GeneralClass.IsValidPermission(db_she, 303, iStrSessGPID, GeneralClass.Action.Edit, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }

                sParam.modified_by = iStrSessNRP;
                sParam.modified_date = DateTime.Now;
                var returnValue = tbl_t_lifetime_apd.Update(db_she, sParam);
                return Json(new { returnValue.status, returnValue.remarks });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            }
        }


        [HttpPost]
        public JsonResult AjaxDelete([FromBody] tbl_t_lifetime_apd sParam)
        {
            string actionName = this.ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            pv_CustLoadSession();

            try
            {
                if (!GeneralClass.IsValidPermission(db_she, 303, iStrSessGPID, GeneralClass.Action.Delete, ref iStrRemarks))
                {
                    return this.Json(new { status = false, remarks = iStrRemarks });
                }
                sParam.modified_by = iStrSessNRP;
                sParam.is_delete = 1;
                sParam.modified_date = DateTime.Now;
                var returnValue = tbl_t_lifetime_apd.Delete(db_she, sParam);
                return Json(new { returnValue.status, returnValue.remarks });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, remarks = ex.Message.ToString() });
            }
        }


    }
}