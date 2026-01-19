using FSI.ScrumManagement.Domain.Entities;

namespace FSI.ScrumManagement.Domain.Interfaces
{
    public interface IBacklogItemRepository : IRepository<BacklogItem, BacklogItemId>
    {
        Task<IEnumerable<BacklogItem>> GetByProjectAsync(ProjectId projectId);
        Task<IEnumerable<BacklogItem>> GetBySprintAsync(SprintId sprintId);
        Task<IEnumerable<BacklogItem>> GetParentsAsync();
    }
}
