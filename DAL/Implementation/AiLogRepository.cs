using DAL.Context;
using DAL.Entity;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Implementation
{
    public class AiLogRepository : IAiLogRepository
    {
        private readonly AppDbContext _context;

        public AiLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveAsync(AiInteraction log)
        {
            _context.AiInteractions.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
