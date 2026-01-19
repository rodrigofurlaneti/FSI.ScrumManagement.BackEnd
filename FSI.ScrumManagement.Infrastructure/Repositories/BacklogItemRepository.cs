using FSI.ScrumManagement.Domain.Entities;
using FSI.ScrumManagement.Domain.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FSI.ScrumManagement.Infrastructure.Repositories
{
    public class BacklogItemRepository : RepositoryBase, IBacklogItemRepository
    {
        public BacklogItemRepository(string connectionString) : base(connectionString) { }

        // --- MÉTODOS DE ESCRITA (COMMANDS) ---

        public async Task AddAsync(BacklogItem item)
        {
            using var conn = new SqlConnection(_connectionString);
            var p = CreateFullParameters(item);

            p.Add("@AuditUser", "System_User");
            p.Add("@AuditSource", "Web");

            await conn.ExecuteAsync("Proc_BacklogItems_Insert", p, commandType: CommandType.StoredProcedure);
        }

        public async Task UpdateAsync(BacklogItem item)
        {
            using var conn = new SqlConnection(_connectionString);
            var p = CreateFullParameters(item);

            var idValue = GetFieldValue(GetFieldValue(item, "_id"), "Value");
            p.Add("@BacklogItemId", idValue);
            p.Add("@AuditUser", "System_User");
            p.Add("@AuditSource", "Web");

            await conn.ExecuteAsync("Proc_BacklogItems_Update", p, commandType: CommandType.StoredProcedure);
        }

        public async Task DeleteAsync(BacklogItemId id)
        {
            using var conn = new SqlConnection(_connectionString);
            var idValue = GetFieldValue(id, "Value");

            await conn.ExecuteAsync("Proc_BacklogItems_Delete",
                new { BacklogItemId = idValue, AuditUser = "System_User" },
                commandType: CommandType.StoredProcedure);
        }

        // --- MÉTODOS DE LEITURA (QUERIES) ---

        public async Task<BacklogItem> GetByIdAsync(BacklogItemId id)
        {
            using var conn = new SqlConnection(_connectionString);
            var idValue = GetFieldValue(id, "Value");

            return await conn.QueryFirstOrDefaultAsync<BacklogItem>(
                "Proc_BacklogItems_GetById",
                new { BacklogItemId = idValue },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<BacklogItem>> GetAllAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<BacklogItem>("Proc_BacklogItems_GetAll", commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<BacklogItem>> GetByProjectAsync(ProjectId projectId)
        {
            using var conn = new SqlConnection(_connectionString);
            var idValue = GetFieldValue(projectId, "Value");
            return await conn.QueryAsync<BacklogItem>("Proc_BacklogItems_GetByProject", new { ProjectId = idValue }, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<BacklogItem>> GetBySprintAsync(SprintId sprintId)
        {
            using var conn = new SqlConnection(_connectionString);
            var idValue = GetFieldValue(sprintId, "Value");
            return await conn.QueryAsync<BacklogItem>("Proc_BacklogItems_GetBySprint", new { SprintId = idValue }, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<BacklogItem>> GetParentsAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<BacklogItem>("Proc_BacklogItems_GetParents", commandType: CommandType.StoredProcedure);
        }

        // --- MAPEAMENTO DE PARÂMETROS ---

        private DynamicParameters CreateFullParameters(BacklogItem item)
        {
            var p = new DynamicParameters();

            // IDs e Hierarquia (Extraindo 'Value' dos Value Objects de ID)
            p.Add("@ProjectId", GetFieldValue(GetFieldValue(item, "_projectId"), "Value"));
            p.Add("@SprintId", GetFieldValue(GetFieldValue(item, "_sprintId"), "Value"));
            p.Add("@ParentItemId", GetFieldValue(GetFieldValue(item, "_parentItemId"), "Value"));
            p.Add("@PredecessorItemId", GetFieldValue(GetFieldValue(item, "_predecessorItemId"), "Value"));

            // Definições e Enumerações
            p.Add("@TypeId", GetFieldValue(item, "_type"));
            p.Add("@StatusId", GetFieldValue(item, "_status"));
            p.Add("@Priority", GetFieldValue(item, "_priority"));

            // Conteúdo Textual (Value Objects Title e Description)
            p.Add("@Title", GetFieldValue(item, "_title"));
            p.Add("@Description", GetFieldValue(item, "_description"));

            // Esforço (Value Object Effort)
            var effort = GetFieldValue(item, "_effort");
            p.Add("@EstimatedHours", GetFieldValue(effort, "_estimated"));
            p.Add("@ActualHours", GetFieldValue(effort, "_actual"));

            // Datas (Value Object Dates)
            var dates = GetFieldValue(item, "_dates");
            p.Add("@TargetEndDate", GetFieldValue(dates, "_targetEnd"));
            p.Add("@ActualStartDate", GetFieldValue(dates, "_actualStart"));
            p.Add("@ActualEndDate", GetFieldValue(dates, "_actualEnd"));

            // Estado
            p.Add("@IsActive", GetFieldValue(item, "_isActive") ?? 1);

            return p;
        }
    }
}