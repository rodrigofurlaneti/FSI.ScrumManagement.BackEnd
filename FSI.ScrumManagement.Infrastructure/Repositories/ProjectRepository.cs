using FSI.ScrumManagement.Domain.Entities;
using FSI.ScrumManagement.Domain.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FSI.ScrumManagement.Infrastructure.Repositories
{
    public class ProjectRepository : RepositoryBase, IProjectRepository
    {
        public ProjectRepository(string connectionString) : base(connectionString) { }

        // CREATE
        public async Task AddAsync(Project project)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();

            // Extraindo campos privados (sem Getters)
            parameters.Add("@Title", GetFieldValue(project, "_title"));
            parameters.Add("@IsActive", GetFieldValue(project, "_isActive"));

            await conn.ExecuteAsync("stp_InsertProject", parameters, commandType: CommandType.StoredProcedure);
        }

        // READ (Single)
        public async Task<Project> GetByIdAsync(ProjectId id)
        {
            using var conn = new SqlConnection(_connectionString);
            var idValue = GetFieldValue(id, "Value");

            return await conn.QueryFirstOrDefaultAsync<Project>(
                "stp_GetProjectById",
                new { Id = idValue },
                commandType: CommandType.StoredProcedure);
        }

        // READ (All)
        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<Project>("stp_GetAllProjects", commandType: CommandType.StoredProcedure);
        }

        // UPDATE
        public async Task UpdateAsync(Project project)
        {
            using var conn = new SqlConnection(_connectionString);
            var p = new DynamicParameters();

            p.Add("@Id", GetFieldValue(GetFieldValue(project, "_id"), "Value"));
            p.Add("@Title", GetFieldValue(project, "_title"));
            p.Add("@IsActive", GetFieldValue(project, "_isActive"));

            await conn.ExecuteAsync("stp_UpdateProject", p, commandType: CommandType.StoredProcedure);
        }

        // DELETE
        public async Task DeleteAsync(ProjectId id)
        {
            using var conn = new SqlConnection(_connectionString);
            var idValue = GetFieldValue(id, "Value");

            await conn.ExecuteAsync("stp_DeleteProject", new { Id = idValue }, commandType: CommandType.StoredProcedure);
        }

        // QUERY ESPECÍFICA
        public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<Project>("stp_GetActiveProjects", commandType: CommandType.StoredProcedure);
        }
    }
}