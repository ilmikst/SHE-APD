using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SHE.Models;

namespace AppLib.Lib
{
    public class GeneralClass
    {
        public enum Action { Edit, Delete, Read, Insert }

        public static bool IsValidPermission(AppsContext _db, int sPrimer, string sGPID, Action sAction, ref string sStrRemarks)
        {
            bool iBlReturn = false;
            string iActionDesc = string.Empty;

            var Tbl_ = _db.vw_menu.Where(f => f.primer == sPrimer && f.gp_id == sGPID).FirstOrDefault();

            if (Tbl_ == null)
            {
                sStrRemarks = "Resticted Area";
                return false;
            }

            switch (sAction)
            {
                case Action.Insert:
                    iBlReturn = (bool)Tbl_.a;
                    iActionDesc = "Insert";
                    break;
                case Action.Delete:
                    iBlReturn = (bool)Tbl_.d;
                    iActionDesc = "Delete";
                    break;
                case Action.Edit:
                    iBlReturn = (bool)Tbl_.e;
                    iActionDesc = "Update";
                    break;
                case Action.Read:
                    iBlReturn = (bool)Tbl_.r;
                    iActionDesc = "Read";
                    break;
                default:
                    break;
            }

            sStrRemarks = iBlReturn ? "Validation Ok !" : string.Format("Anda tidak memiliki otorisasi {0} di form ini !", iActionDesc);
            return iBlReturn;
        }
    }

    public class return_value
    {
        public bool status { get; set; }
        public string remarks { get; set; }
    }



}
