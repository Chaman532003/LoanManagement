using LoanManagement.DataAccess.Data;
using LoanManagement.DataAccess.Interfaces;
using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LoanManagement.DataAccess.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly LoanManagementDbContext _context;

        public DocumentRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public async Task<Document?> GetByIdAsync(int id)
        {
            return await _context.Documents
                .AsNoTracking()
                .Include(d => d.LoanApplication)
                    .ThenInclude(la => la!.User)
                .FirstOrDefaultAsync(d => d.DocumentId == id);
        }

        public async Task<IEnumerable<Document>> GetAllAsync()
        {
            return await _context.Documents
                .AsNoTracking()
                .Include(d => d.LoanApplication)
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> FindAsync(Expression<Func<Document, bool>> predicate)
        {
            return await _context.Documents
                .AsNoTracking()
                .Include(d => d.LoanApplication)
                .Where(predicate)
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();
        }

        public async Task<Document> AddAsync(Document entity)
        {
            entity.UploadedAt = DateTime.UtcNow;
            entity.VerificationStatus = VerificationStatus.Pending;
            await _context.Documents.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(Document entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var document = await _context.Documents.FindAsync(id);
            if (document != null)
            {
                _context.Documents.Remove(document);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Documents
                .AsNoTracking()
                .AnyAsync(d => d.DocumentId == id);
        }

        public async Task<IEnumerable<Document>> GetByLoanApplicationIdAsync(int loanApplicationId)
        {
            return await _context.Documents
                .AsNoTracking()
                .Where(d => d.LoanApplicationId == loanApplicationId)
                .OrderBy(d => d.DocumentType)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetByVerificationStatusAsync(VerificationStatus status)
        {
            return await _context.Documents
                .AsNoTracking()
                .Include(d => d.User)
                .Include(d => d.LoanApplication)
                    .ThenInclude(la => la!.User)
                .Where(d => d.VerificationStatus == status)
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetByDocumentTypeAsync(DocumentType documentType)
        {
            return await _context.Documents
                .AsNoTracking()
                .Include(d => d.LoanApplication)
                .Where(d => d.DocumentType == documentType)
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetByUserIdAsync(int userId)
        {
            return await _context.Documents
                .AsNoTracking()
                .Include(d => d.User)
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();
        }
    }
}