namespace FSI.ScrumManagement.Domain.Entities
{
    public class Description
    {
        private readonly string _value;

        public Description(string value)
        {
            _value = value ?? string.Empty;
        }

        public static Description Empty() => new Description(string.Empty);

        public bool IsLongerThan(int length) => _value.Length > length;

        public override bool Equals(object? obj)
        {
            return obj is Description other && _value == other._value;
        }

        public override int GetHashCode() => _value.GetHashCode();
    }
}