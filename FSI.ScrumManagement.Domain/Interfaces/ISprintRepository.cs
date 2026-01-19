using FSI.ScrumManagement.Domain.Entities;

namespace FSI.ScrumManagement.Domain.Interfaces
{
    public interface ISprintRepository : IRepository<Sprint, SprintId>
    {
        Task<IEnumerable<Sprint>> GetSprintsByProjectAsync(ProjectId projectId);
    }
}
