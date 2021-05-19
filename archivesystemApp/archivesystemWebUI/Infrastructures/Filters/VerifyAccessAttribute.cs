using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace archivesystemWebUI.Infrastructures.Filters
{
    public class VerifyAccessAttribute : FilterAttribute, IActionFilter
    {
        private readonly string accessLevel;

        public VerifyAccessAttribute(string AccessLevel)
        {            
            accessLevel = AccessLevel;
        }
      
        public void OnActionExecuted(ActionExecutedContext filterContext)
        {
           
        }

        public void OnActionExecuting(ActionExecutingContext filterContext)
        {
            CheckAccessLevel(filterContext);
        }

        public void CheckAccessLevel(ActionExecutingContext filterContext)
        {
            if (string.IsNullOrWhiteSpace(accessLevel))
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary {
                {"controller", "FileMeta"},
                {"action", "GetFile"} });
            }
           
        }
        }
    }
