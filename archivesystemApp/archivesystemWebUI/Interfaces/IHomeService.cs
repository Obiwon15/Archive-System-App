using archivesystemWebUI.Models;

namespace archivesystemWebUI.Interfaces
{
    public interface IHomeService
    {
        AdminDashboardCardsVm GetAdminDashboardCount();
        OfficersDashboardCardsVm GetOfficersDashboardCount();
        SecretaryDashboardCardsVm GetSecretaryDashboardCount();
        HodDashBoardCardsVm GetHodDashBoardCount();
    }
}
