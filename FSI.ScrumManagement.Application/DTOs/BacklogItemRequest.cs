namespace FSI.ScrumManagement.Application.DTOs
{
    public record CreateBacklogItemRequest(
            int ProjectId,
            int? SprintId,
            int TypeId,
            string Title,
            string Description,
            int? Priority,
            decimal? EstimatedHours 
        );
}