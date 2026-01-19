using FSI.ScrumManagement.Application.DTOs;
using FSI.ScrumManagement.Application.Interfaces;
using FSI.ScrumManagement.Domain.Entities;
using FSI.ScrumManagement.Domain.Interfaces;

namespace FSI.ScrumManagement.Application.Services
{
    public class BacklogItemAppService : IBacklogItemAppService
    {
        private readonly IBacklogItemRepository _repository;
        private readonly IUnitOfWork _uow;

        public BacklogItemAppService(IBacklogItemRepository repository, IUnitOfWork uow)
        {
            _repository = repository;
            _uow = uow;
        }

        public async Task CreateAsync(CreateBacklogItemRequest request)
        {
            var title = new Title(request.Title);
            var projectId = new ProjectId(request.ProjectId);
            var type = new ItemType(request.TypeId);

            var item = new BacklogItem(new BacklogItemId(0), projectId, title, type);

            if (request.EstimatedHours.HasValue)
            {
                item.UpdateEffort(request.EstimatedHours.Value, 0);
            }

            await _repository.AddAsync(item);
            await _uow.CommitAsync();
        }

        public async Task UpdateEffortAsync(int id, UpdateEffortRequest request)
        {
            var item = await _repository.GetByIdAsync(new BacklogItemId(id))
                ?? throw new Exception("Item não encontrado");

            item.UpdateEffort(request.EstimatedHours, request.ActualHours);

            await _repository.UpdateAsync(item);
            await _uow.CommitAsync();
        }

        public async Task CompleteAsync(int id)
        {
            var item = await _repository.GetByIdAsync(new BacklogItemId(id))
                ?? throw new Exception("Item não encontrado");

            item.Complete();

            await _repository.UpdateAsync(item);
            await _uow.CommitAsync();
        }

        public async Task<IEnumerable<BacklogItemResponse>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();

            return items.Select(x => new BacklogItemResponse(
                0,
                "Título",
                "Status",
                0, 0));
        }
    }
}