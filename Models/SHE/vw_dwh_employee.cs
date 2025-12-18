using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SHE.Models.SHE
{
    [Table("vw_dwh_employee")]
    public class vw_dwh_employee
    {
        [Key]
        public string EMPLOYEE_ID { get; set; }
        public string? FIRST_NAME { get; set; }
        public string? SURNAME { get; set; }
        public string? NAME { get; set; }
        public string? POSITION_ID { get; set; }
        public string? POS_TITLE { get; set; }
        public string? CHANGE_REASON { get; set; }
        public string? CHANGE_REASON_DESC { get; set; }
        public string? DSTRCT_CODE { get; set; }
        public string? WORK_LOC { get; set; }
        public string? WORK_LOC_DESC { get; set; }
        public string? EMP_STATUS { get; set; }
        public string? EMP_STATUS_DESC { get; set; }
        public string? GENDER_CODE { get; set; }
        public string? GENDER_DESC { get; set; }
        public string? EMP_TYPE { get; set; }
        public string? EMP_TYPE_DESC { get; set; }
        public string? STAFF_CATEG { get; set; }
        public string? STAFF_CATEG_DESC { get; set; }
        public string? BIRTH_DATE { get; set; }
        public string? HIRE_DATE { get; set; }
        public string? SERVICE_DATE { get; set; }
        public string? TERMINATION_DATE { get; set; }
        public string? STATUS_HIRE { get; set; }
        public string? STATUS_HIRE_DESC { get; set; }
        public string? POINT_OF_HIRE { get; set; }
        public string? POINT_OF_HIRE_DESC { get; set; }
        public string? ACCOUNT_DOMAIN { get; set; }
        public string? NRP { get; set; }
        public int? AGE { get; set; }
        public string? BLOOD_TYPE { get; set; }
        public string? RELIGION_DESC { get; set; }
        public string? RES_ADDRESS_1 { get; set; }
        public string? RES_ADDRESS_2 { get; set; }
        public string? RES_ADDRESS_3 { get; set; }
        public string? RES_ZIPCODE { get; set; }
        public string? SUPERIOR_ID { get; set; }
        public string? POSITION_START_DATE { get; set; }
        public string? GOLONGAN { get; set; }
        public string? GOL_COMPTCY_LEVEL { get; set; }
        public string? GOL_START_DATE { get; set; }
        public string? HOME_PHONE_NO { get; set; }
        public string? HOME_MOBILE_NO { get; set; }
        public string? RANKS { get; set; }
        public string? RANK_DESC { get; set; }
        public string? RANK_START_DATE { get; set; }
        public string? DEPT_CODE { get; set; }
        public string? DEPT_DESC { get; set; }
        public string? DEPT_CODE_DESC { get; set; }
        public string? DIV_CODE { get; set; }
        public string? DIV_DESC { get; set; }
        public string? DIV_CODE_DESC { get; set; }
        public string? Address_LotusNotes { get; set; }
        public string? Email_Internet { get; set; }
        public int? ACTIVE_STATUS { get; set; }
        public string? GENDER { get; set; }
        public string? NAME_INITCAP { get; set; }
        public string? RELIGION { get; set; }
        public DateTime? MODIFIED_DATE { get; set; }
        public string? RANKS_DESC { get; set; }
        public string? RANKS_START_DATE { get; set; }
        public string? SECONDARY_POSITION_ID { get; set; }
        public string? LAST_EDUCATION { get; set; }
        public string? BIRTH_PLACE { get; set; }
        public string? BIRTH_PLACE_DESC { get; set; }
        public string? GROUP_GOLONGAN { get; set; }
    }
}