using System.Reflection;
using System.Data;
using Microsoft.Data.SqlClient;

namespace FSI.ScrumManagement.Infrastructure.Repositories
{
    public abstract class RepositoryBase
    {
        protected readonly string _connectionString;

        protected RepositoryBase(string connectionString) => _connectionString = connectionString;

        protected object GetFieldValue(object obj, string fieldName)
        {
            if (obj == null) return null;

            var field = obj.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            if (field == null) return null;

            var value = field.GetValue(obj);

            if (value != null && !value.GetType().IsPrimitive && value.GetType() != typeof(string) && value.GetType() != typeof(DateTime))
            {
                var innerField = value.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance).FirstOrDefault();
                return innerField?.GetValue(value) ?? value;
            }

            return value;
        }
    }
}