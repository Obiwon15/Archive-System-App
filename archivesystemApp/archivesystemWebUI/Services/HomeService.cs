using archivesystemDomain.Interfaces;
using archivesystemWebUI.Interfaces;
using archivesystemWebUI.Models;
using System.Linq;
using System.Web;
using Microsoft.AspNet.Identity;

namespace archivesystemWebUI.Services
{
    public class HomeService : IHomeService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleService _roleService;
        private readonly IDeptRepository _deptRepository;
        private readonly IFacultyRepository _facultyRepository;
        private readonly IAccessDetailsRepository _accessDetailsRepository;
        private readonly IApplicationRepo _applicationRepo;
        private static HttpContext Context => HttpContext.Current;
        private static string UserId => Context.User.Identity.GetUserId();
        public HomeService(IUserRepository userRepository, IRoleService roleService, IDeptRepository deptRepository, IFacultyRepository facultyRepository, IAccessDetailsRepository accessDetailsRepository, IApplicationRepo applicationRepo)
        {
            _userRepository = userRepository;
            _roleService = roleService;
            _deptRepository = deptRepository;
            _facultyRepository = facultyRepository;
            _accessDetailsRepository = accessDetailsRepository;
            _applicationRepo = applicationRepo;
        }

        public DashboardCardsVm GetAllCounts()
        {
            var adminVm = new AdminDashboardCardsVm
            {
                Appusers = _userRepository.GetAll().OrderBy(m => m.Name),
                Roles = _roleService.GetAllRoles(),
                Departments = _deptRepository.GetAll(),
                Faculties = _facultyRepository.GetAll(),
                AccessDetails = _accessDetailsRepository.GetAccessDetails().OrderByDescending(m => m.AccessLevel.Level)
            };

            if (Context.User.IsInRole("Admin"))
            {
                //add a new CardsVm as admin does not have an AppUser data
                var card = new CardsVm();
                var vm1 = new DashboardCardsVm
                {
                    AdminDashboardCardsVm = adminVm,
                    CardsViewModel = card
                };

                return vm1;
            }

            var user = _userRepository.Find(c => c.UserId == UserId).SingleOrDefault();
            var userApplications = _applicationRepo.Find(u => u.UserId == user.Id);
            var cardsVm = new CardsVm
            {
                TotalRequests = userApplications.ToArray().Length,
                DeclinedRequests = userApplications.Where(s => s.Approve == false).ToArray().Length,
                SignedRequests = userApplications.Where(s => s.Approve == true).ToArray().Length,
                UnsignedRequests = userApplications.Where(s => s.Approve == null).ToArray().Length
            };

            var vm = new DashboardCardsVm
            {
                AdminDashboardCardsVm = adminVm,
                CardsViewModel = cardsVm
            };

            return vm;
        }
    }
}