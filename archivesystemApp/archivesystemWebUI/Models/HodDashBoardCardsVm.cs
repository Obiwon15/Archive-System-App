using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace archivesystemWebUI.Models
{
    public class HodDashBoardCardsVm
    {
        public int TotalRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int UnApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
    }
}