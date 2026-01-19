namespace FSI.ScrumManagement.Domain.Entities
{
    public class AuditValue
    {
        private readonly string _user;
        private readonly string _source;
        private readonly string _action;
        private readonly DateTime _date;

        public AuditValue(string user, string source, string action)
        {
            _user = user;
            _source = source;
            _action = action;
            _date = DateTime.Now;
        }

        public static AuditValue Create(string user, string action)
            => new AuditValue(user, "System", action);

        public void FillParameters(IDictionary<string, object> parameters)
        {
            parameters.Add("@User", _user);
            parameters.Add("@Source", _source);
            parameters.Add("@Action", _action);
            parameters.Add("@Date", _date);
        }
    }
}