namespace TaskManagementSystem.Application.DTOs
{
    public class TaskQueryParameters
    {
        public string? Status { get; set; }           // e.g., "Pending", "Completed"
        public string? Search { get; set; }           // e.g., "meeting"
        public string? SortBy { get; set; } = "CreatedOn"; // default sort field
        public bool Descending { get; set; } = false; // true = descending
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
