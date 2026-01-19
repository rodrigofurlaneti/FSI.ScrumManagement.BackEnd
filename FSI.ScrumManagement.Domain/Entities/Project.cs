namespace FSI.ScrumManagement.Domain.Entities
{
    public class Project
    {
        private readonly int _id;
        private readonly string _title;
        private bool _isActive;

        public Project(int id, string title)
        {
            _id = id;
            _title = title;
            _isActive = true;
        }

        public void Deactivate() => _isActive = false;

        public dynamic Export() => new { _id, _title, _isActive };
    }
}