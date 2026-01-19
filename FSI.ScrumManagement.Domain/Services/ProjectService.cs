using FSI.ScrumManagement.Domain.Entities;
using FSI.ScrumManagement.Domain.Exceptions;
using FSI.ScrumManagement.Domain.Interfaces;

namespace FSI.ScrumManagement.Domain.Services
{
    public class ProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task CloseProjectAsync(ProjectId projectId)
        {
            var project = await _projectRepository.GetByIdAsync(projectId)
                ?? throw new DomainException("Projeto inexistente");

            project.Deactivate();
            await _projectRepository.UpdateAsync(project);
        }
    }
}