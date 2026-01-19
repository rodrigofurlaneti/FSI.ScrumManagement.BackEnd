using FSI.ScrumManagement.Domain.Entities;

namespace FSI.ScrumManagement.Domain.Interfaces
{
    public interface IBacklogItemHistoryRepository
    {
        Task AddAsync(BacklogItemHistory history);
        Task<IEnumerable<BacklogItemHistory>> GetByItemIdAsync(BacklogItemId itemId);
    }
}
