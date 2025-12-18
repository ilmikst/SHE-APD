using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AppLib.Lib;
using Kendo.DynamicLinqCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SHE.Models;

namespace SHE.Controllers
{
    public class TMonitoringApdUserController : Controller
    {
       string iStrSessNRP, iStrSessNama, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_she;
        private static string baseUrls = new LibBaseUrl().getBaseUrl();
        public TMonitoringApdUserController(AppsContext ctx_she)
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

            if (!GeneralClass.IsValidPermission(db_she, 403, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }
            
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
                var data = db_she.vw_monitoring_apd_user.OrderBy(f => f.is_delete == 0);
                return Json(data.ToDataSourceResult(req));
            }
            catch (Exception ex)
            {
                return Json(new { status = false, Total = 0, Data = JsonConvert.DeserializeObject("[]"), remarks = ex.Message.ToString() });
            }
        }

    }
}