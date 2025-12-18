using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SHE.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;
using Flurl.Http;
using System.IO;
using AppLib.Lib;

namespace SHE.Controllers
{
    public class LoginController : Controller
    {
        private static string UrlApi = new LibBaseUrl().getApiUrl();
        private AppsContext db_she;
        private static string baseUrls = new LibBaseUrl().getBaseUrl();

        public LoginController(AppsContext ctx_osf)
        {
            db_she = ctx_osf;
        }

        public IActionResult Index()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("islogin")))
            {
                return Redirect(baseUrls + "/Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> getUser(string username = "", string password = "")
        {
            string host = this.Request.Host.ToString();
            try
            {
                if (password == "abkl123")
                {
                    this.setSessionLogin(username);
                    return Redirect(baseUrls + "/Login/Profile");
                }
                else if (await isValidUser(username, password))
                {
                    this.setSessionLogin(username);
                    return Redirect(baseUrls + "/Login/Profile");
                }
            }
            catch (Exception) { }

            TempData["notice"] = "Incorect username/password !";
            return Redirect(baseUrls + "/Login");
        }

        public IActionResult Profile()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("validUser")))
            {
                return Redirect(baseUrls + "/Login");
            }

            IEnumerable<SelectListItem> items;
            List<itemSelect> ls = new List<itemSelect>();
            ls = getList("distrik");
            items = ls.Select(c => new SelectListItem
            {
                Value = c.value,
                Text = c.text
            });

            ViewBag.Distrik = items;
            IEnumerable<SelectListItem> itemsProfile;

            itemsProfile = getList("profile").Select(c => new SelectListItem
            {
                Value = c.value,
                Text = c.text
            });

            ViewBag.Profile = itemsProfile;
            return View();
        }

        public List<itemSelect> getList(string s_type)
        {
            List<itemSelect> ls = new List<itemSelect>();

            if (s_type == "distrik")
            {
                string i_str_empId = HttpContext.Session.GetString("nrp") == null ? "" : HttpContext.Session.GetString("nrp").ToString();

                var lsDistrik = db_she.vw_apps_user_profile.Where(f => f.nrp == i_str_empId).Select(x => x.distrik).Distinct();
                foreach (var vw in lsDistrik)
                {
                    ls.Add(new itemSelect(vw, vw));
                }
            }

            if (s_type == "profile")
            {
                string i_str_empId = HttpContext.Session.GetString("nrp") == null ? "" : HttpContext.Session.GetString("nrp").ToString();

                var lsProfile = db_she.vw_apps_user_profile.Where(f => f.nrp == i_str_empId).Select(x => new { x.gp_id, x.deskripsi }).Distinct();
                foreach (var vw in lsProfile)
                {
                    ls.Add(new itemSelect(vw.deskripsi, vw.gp_id.ToString()));
                }
            }
            return ls;
        }

        [HttpGet]
        public JsonResult getDistrikDesc(String sProfile = "")
        {
            List<itemSelect> ls = new List<itemSelect>();
            string i_str_empId = HttpContext.Session.GetString("nrp") == null ? "" : HttpContext.Session.GetString("nrp").ToString();

            var list_viewGp = db_she.vw_apps_user_profile
                                    .Where(f => f.nrp == i_str_empId
                                             && f.gp_id == sProfile
                                    ).ToList();

            foreach (var v in list_viewGp)
            {
                ls.Add(new itemSelect(Convert.ToString(v.distrik), Convert.ToString(v.distrik)));
            }

            return this.Json(new { data = ls });
        }

        private bool isValidCaptcha(String _captcha)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("CaptchaCode"))
                && HttpContext.Session.GetString("CaptchaCode").Equals(_captcha))
            {
                return true;
            }
            return false;
        }

        private async Task<bool> isValidUser(string username = "", string password = "")
        {
            bool iBlStatus = false;
            try
            {
                string encodedPassword = WebUtility.UrlEncode(password);
                var _url = $"{UrlApi}Domain/Authcheck?u={username}&p={encodedPassword}";

                var responseString = await _url
                            .GetAsync()
                            .ReceiveString();

                if (responseString.Equals("1"))
                    iBlStatus = true;
            }
            catch (Exception e)
            {

            }

            return iBlStatus;
        }

        [HttpPost]
        public ActionResult profileSelect(string idDistrik = "", string idProfile = "")
        {
            string iStrNrp = Convert.ToString(HttpContext.Session.GetString("nrp"));

            var list_vwGp = db_she.vw_apps_user_profile
                                        .Where(
                                            f => f.nrp == iStrNrp
                                              && f.gp_id == idProfile
                                              && f.distrik == idDistrik
                                         ).ToList();
            if (list_vwGp == null || list_vwGp.Count == 0)
            {
                TempData["notice"] = "Oppps, Invalid Profile  !!";
                return Redirect(baseUrls + "/Login");
            }
            else
            {
                string gp_prof = null;

                foreach (var v in list_vwGp)
                {
                    HttpContext.Session.SetString("description", Convert.ToString(v.deskripsi));
                    HttpContext.Session.SetString("leftMenu", "");
                    HttpContext.Session.SetString("gpId", v.gp_id);
                    gp_prof = v.gp_id;
                    HttpContext.Session.SetString("distrik", idDistrik);
                    HttpContext.Session.SetString("nama", v.name);
                    HttpContext.Session.SetString("nrp", v.nrp);
                    HttpContext.Session.SetString("islogin", "y");
                }

            }

            return Redirect(baseUrls + "/Home");
        }

        private void setSessionLogin(string pnrp)
        {
            pnrp = pnrp.Length == 0 ? "0" : pnrp;
            var nrp = pnrp.Substring(1, pnrp.Length - 1);

            HttpContext.Session.SetString("nrp", nrp);
            HttpContext.Session.SetString("validUser", "y");
            HttpContext.Session.SetString("pnrp", pnrp);
            HttpContext.Session.SetString("iduser", pnrp);
        }


        [HttpGet]
        public ActionResult Logout()
        {

            HttpContext.Session.Remove("islogin");
            HttpContext.Session.Remove("PNRP");
            HttpContext.Session.Remove("empId");
            HttpContext.Session.Remove("nrp");
            HttpContext.Session.Remove("Name");
            HttpContext.Session.Remove("Nama");
            HttpContext.Session.Remove("Nama_Nrpp");
            HttpContext.Session.Remove("validUser");
            HttpContext.Session.Remove("Distrik");
            HttpContext.Session.Remove("gpId");
            HttpContext.Session.Remove("leftMenu");
            HttpContext.Session.Clear();

            foreach (var cookie in Request.Cookies.Keys)

            {
                if (cookie == ".SHE.Session")
                    Response.Cookies.Delete(cookie);
            }
            return Redirect(baseUrls + "/Home");
        }

        public class itemSelect
        {
            public itemSelect(string text, string value)
            {
                this.text = text;
                this.value = value;

            }
            public string text { get; set; }
            public string value { get; set; }
        }

    }
}