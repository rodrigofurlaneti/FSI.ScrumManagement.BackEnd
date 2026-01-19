using FSI.ScrumManagement.Domain.Entities;
using FSI.ScrumManagement.Domain.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FSI.ScrumManagement.Infrastructure.Repositories
{
    public class SprintRepository : RepositoryBase, ISprintRepository
    {
        public SprintRepository(string connectionString) : base(connectionString) { }

        // CREATE
        public async Task AddAsync(Sprint sprint)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = CreateParameters(sprint);

            await conn.ExecuteAsync("stp_InsertSprint", parameters, commandType: CommandType.StoredProcedure);
        }

        // UPDATE
        public async Task UpdateAsync(Sprint sprint)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = CreateParameters(sprint);

            // Adiciona o ID para a cláusula WHERE da procedure
            parameters.Add("@Id", GetFieldValue(GetFieldValue(sprint, "_id"), "Value"));

            await conn.ExecuteAsync("stp_UpdateSprint", parameters, commandType: CommandType.StoredProcedure);
        }

        // READ (Single)
        public async Task<Sprint> GetByIdAsync(SprintId id)
        {
            using var conn = new SqlConnection(_connectionString);
            var idValue = GetFieldValue(id, "Value");

            return await conn.QueryFirstOrDefaultAsync<Sprint>(
                "stp_GetSprintById",
                new { Id = idValue },
                commandType: CommandType.StoredProcedure);
        }

        // READ (All)
        public async Task<IEnumerable<Sprint>> GetAllAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<Sprint>("stp_GetAllSprints", commandType: CommandType.StoredProcedure);
        }

        // DELETE
        public async Task DeleteAsync(SprintId id)
        {
            using var conn = new SqlConnection(_connectionString);
            var idValue = GetFieldValue(id, "Value");

            await conn.ExecuteAsync("stp_DeleteSprint", new { Id = idValue }, commandType: CommandType.StoredProcedure);
        }

        // QUERY ESPECÍFICA
        public async Task<IEnumerable<Sprint>> GetSprintsByProjectAsync(ProjectId projectId)
        {
            using var conn = new SqlConnection(_connectionString);
            var id = GetFieldValue(projectId, "Value");

            return await conn.QueryAsync<Sprint>(
                "stp_GetSprintsByProject",
                new { ProjectId = id },
                commandType: CommandType.StoredProcedure);
        }

        // Método privado para evitar repetição de código no mapeamento de campos
        private DynamicParameters CreateParameters(Sprint sprint)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@ProjectId", GetFieldValue(sprint, "_projectId"));
            parameters.Add("@Title", GetFieldValue(sprint, "_title"));
            parameters.Add("@IsClosed", GetFieldValue(sprint, "_isClosed"));

            // Acesso aos campos do Value Object Dates
            var dates = GetFieldValue(sprint, "_dates");
            parameters.Add("@CreatedAt", GetFieldValue(dates, "_created"));
            parameters.Add("@UpdatedAt", GetFieldValue(dates, "_updated"));

            return parameters;
        }
    }
}