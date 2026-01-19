using FSI.ScrumManagement.Domain.Entities;
using FSI.ScrumManagement.Domain.Exceptions;
using FSI.ScrumManagement.Domain.Interfaces;

namespace FSI.ScrumManagement.Domain.Services
{
    public class SprintService
    {
        private readonly ISprintRepository _sprintRepository;

        public SprintService(ISprintRepository sprintRepository)
        {
            _sprintRepository = sprintRepository;
        }

        public async Task StartSprintAsync(SprintId id)
        {
            var sprint = await _sprintRepository.GetByIdAsync(id)
                ?? throw new DomainException("Sprint não encontrada");

            sprint.Open();

            await _sprintRepository.UpdateAsync(sprint);
        }
    }
}