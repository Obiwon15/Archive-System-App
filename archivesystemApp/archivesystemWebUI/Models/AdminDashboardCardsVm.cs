using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using archivesystemDomain.Entities;

namespace archivesystemWebUI.Models
{
    public class AdminDashboardCardsVm
    {
        public IEnumerable<AppUser> Appusers { get; set; }
        public IEnumerable<Department> Departments { get; set; }
        public IEnumerable<AccessDetail> AccessDetails { get; set; }
        public IEnumerable<Faculty> Faculties { get; set; }
        public IEnumerable<ApplicationRole> Roles { get; set; }
    }
}