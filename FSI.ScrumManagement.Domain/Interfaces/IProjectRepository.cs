using FSI.ScrumManagement.Domain.Entities;

namespace FSI.ScrumManagement.Domain.Interfaces
{
    public interface IProjectRepository : IRepository<Project, ProjectId>
    {
        Task<IEnumerable<Project>> GetActiveProjectsAsync();
    }
}
