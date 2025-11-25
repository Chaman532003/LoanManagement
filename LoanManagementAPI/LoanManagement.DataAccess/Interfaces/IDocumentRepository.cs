using LoanManagement.DataAccess.Models;
using LoanManagement.DataAccess.Models.Enums;
using System.Linq.Expressions;

namespace LoanManagement.DataAccess.Interfaces
{
    public interface IDocumentRepository
    {
        Task<Document?> GetByIdAsync(int id);
        Task<IEnumerable<Document>> GetAllAsync();
        Task<IEnumerable<Document>> FindAsync(Expression<Func<Document, bool>> predicate);
        Task<Document> AddAsync(Document entity);
        Task UpdateAsync(Document entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Document>> GetByLoanApplicationIdAsync(int loanApplicationId);
        Task<IEnumerable<Document>> GetByVerificationStatusAsync(VerificationStatus status);
        Task<IEnumerable<Document>> GetByDocumentTypeAsync(DocumentType documentType);
        Task<IEnumerable<Document>> GetByUserIdAsync(int userId);
    }
}