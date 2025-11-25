namespace LoanManagement.BusinessLogic.DTOs.Common
{
    public class PaginatedResponseDto<T>
    {
        public IEnumerable<T> Data { get; set; } = null!;
        public int TotalRecords { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
    }
}