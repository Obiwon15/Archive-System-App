using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace archivesystemWebUI.Models
{
    public class SecretaryDashboardCardsVm
    {
        public int TotalRequests { get; set; }
        public int IncomingRequests { get; set; }
        public int ReceivedRequests { get; set; }
        public int RejectedRequests { get; set; }
    }
}