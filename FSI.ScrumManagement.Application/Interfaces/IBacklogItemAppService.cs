using FSI.ScrumManagement.Application.DTOs;

namespace FSI.ScrumManagement.Application.Interfaces
{
    public interface IBacklogItemAppService
    {
        Task CreateAsync(CreateBacklogItemRequest request);
        Task UpdateEffortAsync(int id, UpdateEffortRequest request);
        Task CompleteAsync(int id);
        Task<IEnumerable<BacklogItemResponse>> GetAllAsync();
    }
}
