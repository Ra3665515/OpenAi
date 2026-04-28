namespace WebApplication1.Models
{
    public class CvEmbedding
    {
        public int Id { get; set; }
        public string CvHash { get; set; }
        public string CvName { get; set; }
        public string Embedding { get; set; }
        public DateTime CreatedOn { get; set; }
    }

}
