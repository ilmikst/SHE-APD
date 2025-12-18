using System;
using System.Collections.Generic;
using System.Linq;
using Kendo.DynamicLinqCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AppLib.Lib;
using SHE.Models;
using SHE.Models.SHE;


namespace OSF.Controllers
{
    public class AddUserController : Controller
    {
        string iStrSessNRP, iStrSessDistrik, iStrSessGPID, iStrRemarks;
        private AppsContext db_she;
        public AddUserController(AppsContext ctx_spol)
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

            if (!GeneralClass.IsValidPermission(db_she, 201, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

            ViewBag.leftmenu = this.loadMenu();

            return View();
        }

        public IActionResult MappingUser()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("islogin")))
            {
                return RedirectToAction("Index", "Login");
            }

            this.pv_CustLoadSession();

            if (!GeneralClass.IsValidPermission(db_she, 201, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
            {
                return RedirectToAction("Index", "Unauthorized");
            }

            ViewBag.leftmenu = this.loadMenu();
            ViewBag.profile = getList("gp");
            ViewBag.distrik = getList("distrik");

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

        public IEnumerable<SelectListItem> getList(string s_type)
        {
            List<itemSelect> ls = new List<itemSelect>();
            IEnumerable<SelectListItem> items;
            if (s_type == "gp")
            {
                var tbl_profile_ = db_she.tbl_r_profile;
                foreach (var item in tbl_profile_)
                {
                    ls.Add(new itemSelect { text = item.deskripsi, value = item.gp_id });
                }
            }

            if (s_type == "distrik")
            {
                var data = db_she.vw_dwh_district.OrderBy(f => f.DSTRCT_CODE);
                foreach (var item in data)
                {
                    ls.Add(new itemSelect { text = item.DSTRCT_CODE, value = item.DSTRCT_CODE.ToString() });
                }
            }

            items = ls.Select(c => new SelectListItem
            {
                Value = c.value,
                Text = c.text
            });

            return items;
        }

        public class itemSelect
        {
            public string text { get; set; }
            public string value { get; set; }
        }

        [HttpGet]
        public JsonResult getDistrikDesc(int sProfile = 1000)
        {
            return this.Json(new { data = this.getList("distrik") });
        }

        [HttpPost]
        public JsonResult AjaxReadEmployee([FromBody] DataSourceRequest req)
        {
            bool? iBlStatus = false;
            string iStrRemarks = string.Empty;
            this.pv_CustLoadSession();

            try
            {
                if (GeneralClass.IsValidPermission(db_she, 201, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
                {
                    var data = db_she.vw_dwh_employee.Where(f => f.POSITION_ID != "TERM1");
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
        public JsonResult ajaxInsert(string nrp = "", string gp = "100", string distrik = "")
        {
            bool? iBlStatus = false;
            string iStrRemarks = string.Empty;
            this.pv_CustLoadSession();
            string[] iNrpName = nrp.Split('-');

            if (iNrpName.Length != 2)
            {
                return this.Json(new { error = "Formar NRP tidak valid !!", status = false });
            }

            try
            {
                if (nrp.Trim() == "")
                    return this.Json(new { error = "NRP Belum diisi.. !!", status = false });

                if (GeneralClass.IsValidPermission(db_she, 201, iStrSessGPID, GeneralClass.Action.Insert, ref iStrRemarks))
                {
                    var iUser_ = db_she.tbl_m_user
                        .Where(f => f.nrp.Equals(iNrpName[0].Trim()) && f.gp.Equals(gp) && f.distrik.Equals(distrik));

                    if (iUser_.Count() <= 0)
                    {
                        tbl_m_user iTbl_user = new tbl_m_user();
                        iTbl_user.pid = Guid.NewGuid().ToString();
                        iTbl_user.nrp = iNrpName[0].Trim();
                        // iTbl_user.nama = iNrpName[1].Trim();
                        iTbl_user.gp = gp;
                        iTbl_user.distrik = distrik;
                        iTbl_user.created_by = iStrSessNRP;
                        iTbl_user.created_date = DateTime.Now;
                        iTbl_user.modified_by = iStrSessNRP;
                        iTbl_user.modified_date = DateTime.Now;
                        iTbl_user.is_delete = 0;
                        db_she.tbl_m_user.Add(iTbl_user);
                        db_she.SaveChanges();

                        return this.Json(new { message = "NRP " + nrp + " saved in database", status = true });
                    }
                    else
                    {
                        return this.Json(new { message = "NRP " + nrp + " sudah digunakan", status = false });
                    }
                }
                return Json(new { status = iBlStatus, remarks = iStrRemarks, error = iStrRemarks });
            }
            catch (Exception e)
            {
                return this.Json(new { error = e.ToString(), status = false });
            }
        }

        [HttpPost]
        public JsonResult AjaxRead([FromBody] DataSourceRequest req)
        {
            bool? iBlStatus = false;
            string iStrRemarks = string.Empty;
            this.pv_CustLoadSession();

            try
            {
                if (GeneralClass.IsValidPermission(db_she, 201, iStrSessGPID, GeneralClass.Action.Read, ref iStrRemarks))
                {
                    var list_view = db_she.vw_apps_user_profile;
                    return this.Json(list_view.ToDataSourceResult(req.Take, req.Skip, req.Sort, req.Filter));
                }
                return Json(new { status = iBlStatus, remarks = iStrRemarks, error = iStrRemarks });
            }
            catch (Exception e)
            {
                return this.Json(new { error = e.ToString() });
            }
        }

        [HttpPost]
        public JsonResult AjaxDelete([FromBody] vw_apps_user_profile vw)
        {
            bool? iBlStatus = false;
            string iStrRemarks = string.Empty;
            this.pv_CustLoadSession();

            try
            {
                if (GeneralClass.IsValidPermission(db_she, 201, iStrSessGPID, GeneralClass.Action.Delete, ref iStrRemarks))
                {
                    var _tbl = db_she.tbl_m_user.Where(f => f.pid == vw.pid).FirstOrDefault();

                    if (_tbl != null)
                    {
                        db_she.Remove(_tbl);
                        db_she.SaveChanges();

                        iBlStatus = true;
                        iStrRemarks = "Berhasil menghapus data!";
                    }
                }
                return Json(new { status = iBlStatus, remarks = iStrRemarks, error = iStrRemarks });
            }
            catch (Exception e)
            {
                return this.Json(new { error = e.ToString(), status = false });
            }
        }
    }
}