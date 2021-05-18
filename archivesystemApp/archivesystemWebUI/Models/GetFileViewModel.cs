using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace archivesystemWebUI.Models
{
    public class GetFileViewModel
    {
        public int FileId { get; set; }
        public string FileName { get; set; }

        [Remote(nameof(Controllers.FileMetaController.VerifyAccess), "FileMeta", HttpMethod = "POST")]
        public string AccessCode { get; set; }
    }
}