using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AppLib;
using SHE.Models;
using SHE.Models.SHE;

namespace AppLib.Lib
{
    public class MenuLeftClass
    {
        private string str_menuResult = string.Empty;

        public string recursiveMenu(AppsContext _db, int id, String gpId, string url_ = "")
        {
            url_ = new LibBaseUrl().getBaseUrl();
            try
            {
                List<vw_menu> iListMenu = _db.vw_menu.Where(f => f.gp_id == gpId && f.id == id)
                            .OrderBy(f => f.id).OrderBy(f => f.urutan).ToList();


                foreach (var itemMenu in iListMenu)
                {
                    if (id == 0)
                    {
                        str_menuResult += $"<li class=\"menu-title\" data-key=\"t-menu\">{(string)itemMenu.menu}</li>";
                    }

                    if ((int)itemMenu.menu_link > 0)
                    {
                        recursiveSubMenu(_db, itemMenu.menu_link, gpId, url_);
                    }
                }
                return str_menuResult;
            }
            catch (Exception ex)
            {
                return "Failed load menu" + ex.ToString();
            }
        }

        private void recursiveSubMenu(AppsContext _db, int? id, String gpId, string url_ = "", bool sub = false)
        {
            List<vw_menu> iListMenu = _db.vw_menu.Where(f => f.gp_id == gpId && f.id == id)
                          .OrderBy(f => f.id).OrderBy(f => f.urutan).ToList();

            foreach (var itemMenu in iListMenu)
            {
                string iLink = url_ + (string)itemMenu.link;
                string menuClassIcon = string.IsNullOrEmpty(itemMenu.style_class) ? "" : itemMenu.style_class;
                if (itemMenu.menu_link > 0)
                {
                    String iLinkValid = itemMenu.link == "#" ? "" : $"=\"{itemMenu.link.Trim()}\"";
                    //iLinkValid = $"{url_}{iLinkValid}";

                    str_menuResult += $"<li>";
                    str_menuResult += $"<a href=\"javascript: void(0);\" class=\"has-arrow\">";
                    str_menuResult += $"<i {menuClassIcon}></i>";
                    str_menuResult += $"<span class=\"menu-item\" data-key=\"t-dashboard\">{itemMenu.menu}</span>";
                    str_menuResult += $"</a>";
                }
                else
                {
                    str_menuResult += $"<li>";
                    str_menuResult += $"<a href=\"{iLink}\" >";
                    str_menuResult += $"<i {menuClassIcon}></i>";
                    str_menuResult += $"<span class=\"menu-item\" data-key=\"t-calendar\">{itemMenu.menu}</span>";
                    str_menuResult += $"</a>";
                    str_menuResult += $"</li>";
                }

                if (itemMenu.menu_link > 0)
                {
                    str_menuResult += " <ul class=\"sub-menu\" aria-expanded=\"false\">";
                    recursiveSubMenu(_db, (int)itemMenu.menu_link, gpId, url_, true);
                    str_menuResult += "</ul>";
                    str_menuResult += $"</li>";
                }
            }
        }
    }
}
