using SHE.Models;
using SHE.Models.SHE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppLib.Lib
{
    public class MenuCrossGPIDClass
    {
        List<vw_menuCrossGPID> iList = new List<vw_menuCrossGPID>();

        public List<vw_menuCrossGPID> GetMenuCrossGPID(AppsContext _db, int id = 0, string gpId = "0")
        {
            var iListMenu = _db.vw_menuCrossGPID
                            .Where(f => f.gp_id == gpId && f.id == id)
                            .OrderBy(f => f.id).OrderBy(f => f.urutan);

            foreach (var itemMenu in iListMenu)
            {
                if (id == 0)
                {
                    iList.Add(itemMenu);
                }

                if ((int)itemMenu.menu_link > 0)
                {
                    recursiveSubMenu(_db, (int)itemMenu.menu_link, gpId);
                }
            }
            return iList;
        }

        private void recursiveSubMenu(AppsContext _db, int id = 0, string gpId = "0")
        {
            var iListMenu = _db.vw_menuCrossGPID
                        .Where(f => f.gp_id == gpId && f.id == id)
                        .OrderBy(f => f.id).OrderBy(f => f.urutan);

            foreach (var itemMenu in iListMenu)
            {
                itemMenu.menu = "    --    " + itemMenu.menu;
                iList.Add(itemMenu);
                if ((int)itemMenu.menu_link > 0)
                {
                    recursiveSubSubMenu(_db, (int)itemMenu.menu_link, gpId);
                }
            }
        }

        private void recursiveSubSubMenu(AppsContext _db, int id = 0, string gpId = "0")
        {
            var iListMenu = _db.vw_menuCrossGPID
                        .Where(f => f.gp_id == gpId && f.id == id)
                        .OrderBy(f => f.id).OrderBy(f => f.urutan);

            foreach (var itemMenu in iListMenu)
            {
                itemMenu.menu = "    ----    " + itemMenu.menu;
                iList.Add(itemMenu);
            }
        }
    }
}
