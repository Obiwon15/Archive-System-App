using archivesystemDomain.Entities;
using archivesystemWebUI.Interfaces;
using Microsoft.AspNet.Identity;
using Ninject;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace archivesystemWebUI.Infrastructures.Filters
{
    public class VerifyAccessAttribute : FilterAttribute, IActionFilter
    {
     
        private readonly ApplicationDbContext _context= new ApplicationDbContext();

        public void OnActionExecuting(ActionExecutingContext filterContext)
        {
           
            CheckAccessLevel(filterContext);
        }

        public void CheckAccessLevel(ActionExecutingContext filterContext)
        {
            var userId = filterContext.HttpContext.User.Identity.GetUserId();
            var appUserId = _context.AppUsers.FirstOrDefault(m => m.UserId == userId).Id;
            var userAccessLevel = _context.AccessDetails.FirstOrDefault(m => m.AppUserId == appUserId).AccessLevelId;
            var fileId = (int)HttpContext.Current.Session["FileId"];
            var file = _context.Files.FirstOrDefault(m => m.Id == fileId);

            if (userAccessLevel < file.AccessLevelId)
            {
                filterContext.Controller.TempData["FileAccessError"] = "You do not have access to download this file";
                filterContext.Result = new RedirectResult($"/folders/{file.FolderId}");
            }
        }

        public void OnActionExecuted(ActionExecutedContext filterContext)
        {
            
        }
    }
}
