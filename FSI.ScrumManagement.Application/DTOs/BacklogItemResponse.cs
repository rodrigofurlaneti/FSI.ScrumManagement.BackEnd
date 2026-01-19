namespace FSI.ScrumManagement.Application.DTOs
{
    public record BacklogItemResponse(
        int Id,
        string Title,
        string Status,
        decimal EstimatedHours,
        decimal ActualHours);
}