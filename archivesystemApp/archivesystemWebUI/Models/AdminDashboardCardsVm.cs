using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using archivesystemDomain.Entities;

namespace archivesystemWebUI.Models
{
    public class AdminDashboardCardsVm
    {
        public int Appusers { get; set; }
        public int Departments { get; set; }
        public int AccessDetails { get; set; }
        public int Faculties { get; set; }
        public int Roles { get; set; }
    }
}