using FSI.ScrumManagement.Domain.Entities;
using FSI.ScrumManagement.Domain.Exceptions;
using FSI.ScrumManagement.Domain.Interfaces;

namespace FSI.ScrumManagement.Domain.Services
{
    public class BacklogItemService
    {
        private readonly IBacklogItemRepository _backlogRepository;
        private readonly ISprintRepository _sprintRepository;

        public BacklogItemService(IBacklogItemRepository backlogRepository, ISprintRepository sprintRepository)
        {
            _backlogRepository = backlogRepository;
            _sprintRepository = sprintRepository;
        }

        public async Task AssignToSprintAsync(BacklogItemId itemId, SprintId sprintId)
        {
            var item = await _backlogRepository.GetByIdAsync(itemId)
                ?? throw new DomainException("Item não encontrado");

            var sprint = await _sprintRepository.GetByIdAsync(sprintId)
                ?? throw new DomainException("Sprint não encontrada");

            //item.MoveToSprint(sprint);

            await _backlogRepository.UpdateAsync(item);
        }
    }
}