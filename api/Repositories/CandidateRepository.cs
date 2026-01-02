using api.Models;
using Dapper;
using System.Data;
using System.Data.SqlClient;

namespace api.Repositories
{
    public class CandidateRepository
    {
        private readonly string _connectionString;

        public CandidateRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnectionString");
        }

        public async Task<CandidateDetailDto> GetCandidateByIdAsync(int candidateId)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@CandidateId", candidateId, DbType.Int32);

            await conn.OpenAsync();

            var result = await conn.QueryFirstOrDefaultAsync<CandidateDetailDto>(
                "PR_Candidates_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }

        public async Task<(List<CandidateListItemDto> Items, int TotalCount)>
            GetAllCandidatesPagedAsync(
                int pageNumber = 1,
                int pageSize = 20,
                string searchText = null,
                int? skillId = null,
                string sortBy = "created_at",
                string sortDir = "DESC")
        {
            using var conn = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@PageNumber", pageNumber, DbType.Int32);
            parameters.Add("@PageSize", pageSize, DbType.Int32);
            parameters.Add("@SearchText", searchText, DbType.String);
            parameters.Add("@SkillId", skillId, DbType.Int32);
            parameters.Add("@SortBy", sortBy, DbType.String);
            parameters.Add("@SortDir", sortDir, DbType.String);

            await conn.OpenAsync();

            var rows = await conn.QueryAsync<CandidateListItemDto>(
                "PR_Candidates_GetAllPaged",
                parameters,
                commandType: CommandType.StoredProcedure);

            var list = rows.ToList();
            int total = list.Any() ? list[0].TotalCount : 0;

            return (list, total);
        }

        public async Task<CandidateDetailDto> CreateCandidateAsync(CandidateCreateRequest request)
        {
            using var conn = new SqlConnection(_connectionString);

            var tvp = new DataTable();
            tvp.Columns.Add("Id", typeof(int));

            if (request.SkillIds != null)
            {
                foreach (var id in request.SkillIds.Distinct())
                {
                    tvp.Rows.Add(id);
                }
            }

            var parameters = new DynamicParameters();
            parameters.Add("@CandidateName", request.CandidateName, DbType.String);
            parameters.Add("@CandidateEmail", request.CandidateEmail, DbType.String);
            parameters.Add("@CandidatePhone", request.CandidatePhone, DbType.String);
            parameters.Add("@CandidateImage", request.CandidateImage, DbType.String);
            parameters.Add("@ResumeUrl", request.ResumeUrl, DbType.String);
            parameters.Add("@ResumeText", request.ResumeText, DbType.String);
            parameters.Add("@UserId", request.UserId, DbType.Int32);
            parameters.Add("@SkillIds", tvp.AsTableValuedParameter("TVP_IntList"));

            await conn.OpenAsync();

            try
            {
                var created = await conn.QueryFirstOrDefaultAsync<CandidateDetailDto>(
                    "PR_Candidates_Create",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return created;
            }
            catch (SqlException ex) when (ex.Number == 50001)
            {
                // Custom duplicate email error
                throw new InvalidOperationException(ex.Message, ex);
            }
        }

        /// Updates an existing candidate and replaces their skills with the provided SkillIds list.
        /// Returns the updated candidate details including a comma-separated skills string.
        public async Task<CandidateDetailDto> UpdateCandidateAsync(int candidateId, CandidateCreateRequest request)
        {
            using var conn = new SqlConnection(_connectionString);

            var tvp = new DataTable();
            tvp.Columns.Add("Id", typeof(int));

            if (request.SkillIds != null)
            {
                foreach (var id in request.SkillIds.Distinct())
                {
                    tvp.Rows.Add(id);
                }
            }

            var parameters = new DynamicParameters();
            parameters.Add("@CandidateId", candidateId, DbType.Int32);
            parameters.Add("@CandidateName", request.CandidateName, DbType.String);
            parameters.Add("@CandidateEmail", request.CandidateEmail, DbType.String);
            parameters.Add("@CandidatePhone", request.CandidatePhone, DbType.String);
            parameters.Add("@CandidateImage", request.CandidateImage, DbType.String);
            parameters.Add("@ResumeUrl", request.ResumeUrl, DbType.String);
            parameters.Add("@ResumeText", request.ResumeText, DbType.String);
            parameters.Add("@UserId", request.UserId, DbType.Int32);
            parameters.Add("@SkillIds", tvp.AsTableValuedParameter("TVP_IntList"));

            await conn.OpenAsync();

            try
            {
                var updated = await conn.QueryFirstOrDefaultAsync<CandidateDetailDto>(
                    "PR_Candidates_Update",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return updated;
            }
            catch (SqlException ex) when (ex.Number == 50002)
            {
                // Candidate not found
                throw new KeyNotFoundException(ex.Message, ex);
            }
            catch (SqlException ex) when (ex.Number == 50003)
            {
                // Duplicate email for another candidate
                throw new InvalidOperationException(ex.Message, ex);
            }
        }


        /// Gets all applications for a candidate, including job and status info.
        public async Task<List<CandidateApplicationDto>> GetCandidateApplicationsAsync(int candidateId)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@CandidateId", candidateId, DbType.Int32);

            await conn.OpenAsync();

            var rows = await conn.QueryAsync<CandidateApplicationDto>(
                "PR_Candidates_GetApplications",
                parameters,
                commandType: CommandType.StoredProcedure);

            return rows.ToList();
        }


        /// Soft-deletes a candidate by setting is_deleted = 1.
        /// Throws KeyNotFoundException if candidate does not exist or is already deleted.

        public async Task DeleteCandidateAsync(int candidateId)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@CandidateId", candidateId, DbType.Int32);

            await conn.OpenAsync();

            try
            {
                await conn.ExecuteAsync(
                    "PR_Candidates_Delete",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
            catch (SqlException ex) when (ex.Number == 50002)
            {
                throw new KeyNotFoundException(ex.Message, ex);
            }
        }

        
    }
}
