namespace FSI.ScrumManagement.Domain.Entities
{
    public class Sprint
    {
        private readonly SprintId _id;
        private readonly ProjectId _projectId;
        private readonly Title _title;
        private readonly Dates _dates;
        private bool _isClosed;

        public Sprint(SprintId id, ProjectId projectId, Title title, Dates dates)
        {
            _id = id;
            _projectId = projectId;
            _title = title;
            _dates = dates;
            _isClosed = true; // Sprints começam fechadas/planejadas
        }

        public void Open() => _isClosed = false;

        public void Close() => _isClosed = true;

        // No Calisthenics, validações de igualdade são feitas assim:
        public bool IsSameProject(ProjectId otherProjectId)
            => _projectId.Equals(otherProjectId);
    }
}