using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using archivesystemDomain.Interfaces;
using archivesystemWebUI.Interfaces;
using archivesystemWebUI.Models;
using Microsoft.AspNet.Identity;

namespace archivesystemWebUI.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IHomeService _homeService;

        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }
        public ActionResult Index()
        {
            if (User.IsInRole("Admin"))
            {
                var adminVm = _homeService.GetAdminDashboardCount();
                return View(adminVm);
            }

            if (User.IsInRole("Secretary"))
            {
                var secretaryVm = _homeService.GetSecretaryDashboardCount();
                return View(secretaryVm);
            }

            if (User.IsInRole("DeptOfficer"))
            {
                var officerVm = _homeService.GetOfficersDashboardCount();
                return View(officerVm);
            }

            if (User.IsInRole("HOD"))
            {
                var hodVm = _homeService.GetHodDashBoardCount();
                return View(hodVm);
            }

            return View();
        }

        public ActionResult EmployeeDashboard()
        {          


            return View();
        }

      
    }
}