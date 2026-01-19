namespace FSI.ScrumManagement.Domain.Entities
{
    public class ItemStatus
    {
        private readonly int _id;
        private const int NewStatusId = 1;
        private const int CompletedStatusId = 3;

        public ItemStatus(int id)
        {
            _id = id;
        }

        public static ItemStatus New() => new ItemStatus(NewStatusId);

        public ItemStatus TransitionToCompleted() => new ItemStatus(CompletedStatusId);

        public bool IsCompleted() => _id == CompletedStatusId;

        public override bool Equals(object? obj)
        {
            return obj is ItemStatus other && _id == other._id;
        }

        public override int GetHashCode() => _id.GetHashCode();
    }
}