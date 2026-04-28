using WebApplication1.Services;

namespace WebApplication1.Model
{
    public class CvJob
    {
        public string CvText { get; set; }
        public string JobDescription { get; set; }

        public TaskCompletionSource<CvAnalysisResult> Completion { get; set; }
    }
}
