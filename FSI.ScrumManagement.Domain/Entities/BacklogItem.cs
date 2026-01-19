using FSI.ScrumManagement.Domain.Exceptions;

namespace FSI.ScrumManagement.Domain.Entities
{
    public class BacklogItem
    {
        private readonly BacklogItemId _id;
        private readonly ProjectId _projectId;
        private SprintId? _sprintId;
        private readonly ItemType _type;
        private ItemStatus _status;
        private readonly Title _title;
        private Effort _effort;
        private Dates _dates;
        private BacklogItemId? _parentItemId;
        private Description _description;
        private bool _isActive;

        public BacklogItem(BacklogItemId id, ProjectId projectId, Title title, ItemType type)
        {
            _id = id;
            _projectId = projectId;
            _title = title;
            _type = type;
            _description = Description.Empty(); 
            _status = ItemStatus.New();
            _effort = Effort.Empty();
            _dates = Dates.Now();
            _isActive = true; 
        }

        public void SetParent(BacklogItemId parentId)
        {
            _parentItemId = parentId;
            _dates = _dates.Touch();
        }

        public void MoveToSprint(SprintId sprintId)
        {
            _sprintId = sprintId;
            _dates = _dates.Touch();
        }

        public void UpdateDescription(Description description)
        {
            _description = description;
            _dates = _dates.Touch();
        }

        public void UpdateEffort(decimal estimated, decimal actual)
        {
            _effort = new Effort(estimated, actual);
            _dates = _dates.Touch();
        }

        public void Complete()
        {
            _status = _status.TransitionToCompleted();
            _dates = _dates.MarkFinished();
        }

        public void Deactivate()
        {
            _isActive = false;
            _dates = _dates.Touch();
        }
    }
}