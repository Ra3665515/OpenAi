using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entity
{
    public class AiInteraction
    {
        public int Id { get; set; }

        public required string Endpoint { get; set; }

        public string RequestData { get; set; }

        public string ResponseData { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
