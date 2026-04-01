using DAL.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Interfaces
{
    public interface IAiLogRepository
    {
        Task SaveAsync(AiInteraction log);
    }
}
