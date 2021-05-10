using archivesystemDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace archivesystemWebUI.Models
{
    public class OfficersDashboardCardsVm
    {
        public int TotalRequests { get; set; }
        public int SignedRequests { get; set; }
        public int UnsignedRequests { get; set; }
        public int DeclinedRequests { get; set; }
    }
}