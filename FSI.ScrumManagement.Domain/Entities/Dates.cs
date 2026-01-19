namespace FSI.ScrumManagement.Domain.Entities
{
    public class Dates
    {
        private readonly DateTime _created;
        private readonly DateTime _updated;
        private readonly DateTime? _targetEnd;
        private readonly DateTime? _actualEnd;

        public Dates(DateTime created, DateTime updated, DateTime? target, DateTime? actual)
        {
            _created = created;
            _updated = updated;
            _targetEnd = target;
            _actualEnd = actual;
        }

        public static Dates Now()
            => new Dates(DateTime.Now, DateTime.Now, null, null);

        // Retorna uma nova instância (Imutabilidade)
        public Dates MarkFinished()
            => new Dates(_created, DateTime.Now, _targetEnd, DateTime.Now);

        public Dates Touch()
            => new Dates(_created, DateTime.Now, _targetEnd, _actualEnd);
    }
}