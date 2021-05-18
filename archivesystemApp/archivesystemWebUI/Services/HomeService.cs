using archivesystemDomain.Interfaces;
using archivesystemWebUI.Interfaces;
using archivesystemWebUI.Models;
using System.Linq;

namespace archivesystemWebUI.Services
{
    public class HomeService : IHomeService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleService _roleService;
        private readonly IApplicationService _applicationService;
        private readonly IDeptRepository _deptRepository;
        private readonly IFacultyRepository _facultyRepository;
        private readonly IAccessDetailsRepository _accessDetailsRepository;
        
        public HomeService(IUserRepository userRepository, IRoleService roleService, IApplicationService applicationService ,IDeptRepository deptRepository, IFacultyRepository facultyRepository, IAccessDetailsRepository accessDetailsRepository)
        {
            _userRepository = userRepository;
            _roleService = roleService;
            _applicationService = applicationService;
            _deptRepository = deptRepository;
            _facultyRepository = facultyRepository;
            _accessDetailsRepository = accessDetailsRepository;
        }

        public AdminDashboardCardsVm GetAdminDashboardCount()
        {
            var adminVm = new AdminDashboardCardsVm
            {
                Appusers = _userRepository.GetAll().OrderBy(m => m.Name).Count(),
                Roles = _roleService.GetAllRoles().Count(),
                Departments = _deptRepository.GetAll().Count(),
                Faculties = _facultyRepository.GetAll().Count(),
                AccessDetails = _accessDetailsRepository.GetAccessDetails().OrderByDescending(m => m.AccessLevel.Level).Count()
            };

            return adminVm;
        }

        public OfficersDashboardCardsVm GetOfficersDashboardCount()
        {
            var officerVm = new OfficersDashboardCardsVm
            {
                TotalRequests = _applicationService.UserApplications().Count(),
                DeclinedRequests = _applicationService.ApplicationsToSign(false).Count(),
                SignedRequests = _applicationService.ApplicationsToSign(true).Count(),
                UnsignedRequests = _applicationService.ApplicationsToSign().Count()
            };

            return officerVm;
        }

        public SecretaryDashboardCardsVm GetSecretaryDashboardCount()
        {
            var secretaryVm = new SecretaryDashboardCardsVm
            {
                TotalRequests = _applicationService.UserApplications().Count(),
                IncomingRequests = _applicationService.IncomingAppsApplications().Count(),
                ReceivedRequests = _applicationService.IncomingAppsApplications(false, true).Count(),
                RejectedRequests = _applicationService.IncomingAppsApplications(false, false).Count()
            };

            return secretaryVm;
        }

        public HodDashBoardCardsVm GetHodDashBoardCount()
        {
            var hodVm = new HodDashBoardCardsVm
            {
                TotalRequests = _applicationService.UserApplications().Count(),
                RejectedRequests = _applicationService.IncomingAppsApplications(false, false).Count(),
                ApprovedRequests = _applicationService.ApplicationsToApprove(true, true).Count(),
                UnApprovedRequests = _applicationService.ApplicationsToApprove(true, false).Count()
            };

            return hodVm;
        }

    }
}