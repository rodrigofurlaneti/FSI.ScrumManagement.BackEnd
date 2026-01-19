using FSI.ScrumManagement.Domain.Exceptions;

namespace FSI.ScrumManagement.Domain.Entities
{
    public class Effort
    {
        private readonly decimal _estimated;
        private readonly decimal _actual;

        public Effort(decimal estimated, decimal actual)
        {
            if (estimated < 0 || actual < 0)
                throw new DomainException("Esforço não pode ser negativo");

            _estimated = estimated;
            _actual = actual;
        }

        public static Effort Empty() => new Effort(0, 0);
    }
}