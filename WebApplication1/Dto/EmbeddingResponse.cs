namespace WebApplication1.Dto
{
    public class EmbeddingResponse
    {
        public List<EmbeddingData> data { get; set; }
    }

    public class EmbeddingData
    {
        public float[] embedding { get; set; }
    }
}
