using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppLib.Lib;
using SHE.Models;

namespace SHE.Controllers
{
    public class AuthUserController : Controller
    {
        string iStrSessNRP, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_she;
        public AuthUserController(AppsContext ctx_spol)
        {
            db_she = ctx_spol;
        }

        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("islogin")))
            {
                return RedirectToAction("Index", "Login");
            }

            this.pv_CustLoadSession();

            if (!GeneralClass.IsValidPermission(db_she, 202, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

            ViewBag.leftmenu = this.loadMenu();

            return View();
        }

        private string loadMenu()
        {
            var iUrls = "";
            return new MenuLeftClass().recursiveMenu(db_she, 0, iStrSessGPID, iUrls);
        }

        private void pv_CustLoadSession()
        {
            try
            {
                iStrSessNRP = (string)HttpContext.Session.GetString("nrp");
                iStrSessDistrik = (string)HttpContext.Session.GetString("distrik");
                iStrSessGPID = HttpContext.Session.GetString("gpId") == null ? "" : HttpContext.Session.GetString("gpId");
            }
            catch (Exception) { }
        }

        [HttpPost]
        public JsonResult AjaxRead(string sGPID)
        {
            bool? iBlStatus = false;
            string iStrRemarks = string.Empty;
            this.pv_CustLoadSession();

            try
            {
                if (GeneralClass.IsValidPermission(db_she, 202, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
                {
                    var iList = new MenuCrossGPIDClass().GetMenuCrossGPID(db_she, 0, sGPID);
                    return this.Json(new { Data = iList, Total = iList.Count() });
                }
                return Json(new { status = iBlStatus, remarks = iStrRemarks, error = iStrRemarks });
            }
            catch (Exception e)
            {
                return this.Json(new { error = e.ToString() });
            }
        }

        [HttpPost]
        public JsonResult AjaxGroup()
        {
            var tbl_profile = db_she.tbl_r_profile.ToList();
            return Json(new { Total = tbl_profile.Count(), Data = tbl_profile });
        }

        [HttpPost]
        public JsonResult AjaxUpdateCheckBox([FromBody] IEnumerable<SetMenuGP_class> s_cls_data)
        {
            try
            {
                foreach (SetMenuGP_class data in s_cls_data)
                {
                    db_she.Database.ExecuteSqlRaw("apps.cusp_SetMenuGP @p0, @p1, @p2, @p3, @p4, @p5, @p6",
                        parameters: new[] { data.primer.ToString(),data.gp_id.ToString(), data.ischek.ToString(), data.a.ToString(),
                                data.d.ToString(), data.e.ToString(), data.r.ToString() });
                }

                return this.Json(new { remark = "Data Berhasil diubah" });
            }
            catch (Exception e)
            {
                return this.Json(new { error = e.ToString(), status = false });
            }
        }

        public class SetMenuGP_class
        {
            public int primer { get; set; }
            public string gp_id { get; set; }
            public bool ischek { get; set; }
            public bool a { get; set; }
            public bool d { get; set; }
            public bool e { get; set; }
            public bool r { get; set; }
        }
    }
}