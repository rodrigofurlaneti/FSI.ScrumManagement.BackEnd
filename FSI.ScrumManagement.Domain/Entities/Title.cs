using FSI.ScrumManagement.Domain.Exceptions;

namespace FSI.ScrumManagement.Domain.Entities
{
    public class Title
    {
        private readonly string _value;

        public Title(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Título obrigatório");

            if (value.Length > 200)
                throw new DomainException("Título muito longo");

            _value = value;
        }

        public bool IsSameAs(string otherValue) => _value.Equals(otherValue);

        public override bool Equals(object? obj)
        {
            return obj is Title other && _value == other._value;
        }

        public override int GetHashCode() => _value.GetHashCode();
    }
}