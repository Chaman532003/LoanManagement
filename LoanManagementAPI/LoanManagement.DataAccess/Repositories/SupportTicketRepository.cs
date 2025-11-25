using LoanManagement.DataAccess.Data;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LoanManagement.DataAccess.Repositories
{
    public class SupportTicketRepository : ISupportTicketRepository
    {
        private readonly LoanManagementDbContext _context;

        public SupportTicketRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<SupportTicket?> GetByIdAsync(int id)
        {
            return await _context.SupportTickets
                .AsNoTracking()
                .Include(st => st.User)
                .FirstOrDefaultAsync(st => st.TicketId == id);
        }

        public async Task<IEnumerable<SupportTicket>> GetAllAsync()
        {
            return await _context.SupportTickets
                .AsNoTracking()
                .Include(st => st.User)
                .OrderByDescending(st => st.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<SupportTicket>> FindAsync(Expression<Func<SupportTicket, bool>> predicate)
        {
            return await _context.SupportTickets
                .AsNoTracking()
                .Include(st => st.User)
                .Where(predicate)
                .OrderByDescending(st => st.CreatedAt)
                .ToListAsync();
        }

        public async Task<SupportTicket> AddAsync(SupportTicket entity)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.Status = TicketStatus.Open;
            await _context.SupportTickets.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(SupportTicket entity)
        {
            if (entity.Status == TicketStatus.Closed && entity.ResolvedAt == null)
            {
                entity.ResolvedAt = DateTime.UtcNow;
            }
            var existingEntity = await _context.SupportTickets.FindAsync(entity.TicketId);
            if (existingEntity != null)
            {
                existingEntity.Status = entity.Status;
                existingEntity.Response = entity.Response;
                existingEntity.ResolvedAt = entity.ResolvedAt;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var ticket = await _context.SupportTickets.FindAsync(id);
            if (ticket != null)
            {
                _context.SupportTickets.Remove(ticket);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.SupportTickets
                .AsNoTracking()
                .AnyAsync(st => st.TicketId == id);
        }

        public async Task<IEnumerable<SupportTicket>> GetByUserIdAsync(int userId)
        {
            return await _context.SupportTickets
                .AsNoTracking()
                .Where(st => st.UserId == userId)
                .OrderByDescending(st => st.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<SupportTicket>> GetByStatusAsync(TicketStatus status)
        {
            return await _context.SupportTickets
                .AsNoTracking()
                .Include(st => st.User)
                .Where(st => st.Status == status)
                .OrderByDescending(st => st.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<SupportTicket>> GetOpenTicketsAsync()
        {
            return await _context.SupportTickets
                .AsNoTracking()
                .Include(st => st.User)
                .Where(st => st.Status == TicketStatus.Open || st.Status == TicketStatus.InProgress)
                .OrderBy(st => st.CreatedAt)
                .ToListAsync();
        }
    }
}