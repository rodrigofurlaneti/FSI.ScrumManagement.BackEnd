namespace FSI.ScrumManagement.Domain.Entities
{
    public class BacklogItemHistory
    {
        private readonly int _historyId;
        private readonly BacklogItemId _itemId;
        private readonly AuditValue _audit;

        public BacklogItemHistory(BacklogItemId itemId, AuditValue audit)
        {
            _itemId = itemId;
            _audit = audit;
        }
    }
}