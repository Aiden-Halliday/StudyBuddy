namespace StudyBuddy.ViewModels.Admin
{
    public class AdminReportAttachmentViewModel
    {
        public int ChatAttachmentId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }
    }
}

