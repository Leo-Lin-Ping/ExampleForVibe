using System;
using System.Collections.Generic;

namespace MyDashboardApp.Models
{
    public class FileManagerViewModel
    {
        public Guid? SelectedFileGuid { get; set; }
        public List<Guid> UploadedFileGuids { get; set; } = new();
    }
}