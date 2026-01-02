using api.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace api.Repositories
{
    public class JobRepository
    {
        private readonly string _connectionString;

        public JobRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnectionString");
        }

        public async Task<(List<JobDto> Jobs, int TotalCount)> GetAllJobsPagedAsync(int pageNumber, int pageSize)
        {
            using var conn = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@PageNumber", pageNumber);
            parameters.Add("@PageSize", pageSize);

            var results = await conn.QueryAsync<JobDto>(
                "PR_Jobs_GetAllJobsPaged",
                parameters,
                commandType: CommandType.StoredProcedure);

            var list = results.ToList();
            int total = list.Any() ? list[0].TotalCount : 0;

            return (list, total);
        }

        public async Task<JobDetailDto> GetJobByIdAsync(int jobId)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@JobId", jobId, DbType.Int32);

            await conn.OpenAsync();
            var result = await conn.QueryFirstOrDefaultAsync<JobDetailDto>(
                "PR_Jobs_GetJobById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result; 
        }

        public async Task<int> AddJobAsync(JobCreateDto dto)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@JobTitle", dto.JobTitle, DbType.String);
            parameters.Add("@Description", dto.Description, DbType.String);
            parameters.Add("@PostingDate", dto.PostingDate.HasValue ? dto.PostingDate.Value.Date : (object)DBNull.Value, DbType.Date);
            parameters.Add("@ApplicationDeadline", dto.ApplicationDeadline.HasValue ? dto.ApplicationDeadline.Value.Date : (object)DBNull.Value, DbType.Date);
            parameters.Add("@StatusId", dto.StatusId, DbType.Int32);
            parameters.Add("@Dept", dto.Dept, DbType.String);
            parameters.Add("@Location", dto.Location, DbType.String);
            parameters.Add("@MinExperience", dto.MinExperience, DbType.Decimal);
            parameters.Add("@MaxExperience", dto.MaxExperience, DbType.Decimal);
            parameters.Add("@Openings", dto.Openings, DbType.Int32);
            parameters.Add("@CreatedBy", dto.CreatedBy, DbType.Int32);
            parameters.Add("@SkillIds", dto.SkillIds, DbType.String);

            await conn.OpenAsync();

            var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                "PR_Jobs_AddJob",
                parameters,
                commandType: CommandType.StoredProcedure);

            if (result == null)
                return 0;

            // dynamic result has job_id column
            int jobId = (int)result.job_id;
            return jobId;
        }

        public async Task<bool> UpdateJobAsync(int jobId, JobUpdateDto dto)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();

            parameters.Add("@JobId", jobId, DbType.Int32);
            parameters.Add("@JobTitle", dto?.JobTitle, DbType.String);
            parameters.Add("@Description", dto?.Description, DbType.String);
            parameters.Add("@PostingDate", dto?.PostingDate.HasValue == true ? dto.PostingDate.Value.Date : (object)DBNull.Value, DbType.Date);
            parameters.Add("@ApplicationDeadline", dto?.ApplicationDeadline.HasValue == true ? dto.ApplicationDeadline.Value.Date : (object)DBNull.Value, DbType.Date);
            parameters.Add("@StatusId", dto?.StatusId, DbType.Int32);
            parameters.Add("@Dept", dto?.Dept, DbType.String);
            parameters.Add("@Location", dto?.Location, DbType.String);
            parameters.Add("@MinExperience", dto?.MinExperience, DbType.Decimal);
            parameters.Add("@MaxExperience", dto?.MaxExperience, DbType.Decimal);
            parameters.Add("@Openings", dto?.Openings, DbType.Int32);
            parameters.Add("@UpdatedBy", dto?.UpdatedBy, DbType.Int32);

            // SkillIds: if dto.SkillIds is null -> pass NULL; if empty string -> pass empty; else pass CSV
            if (dto == null || dto.SkillIds == null)
                parameters.Add("@SkillIds", null, DbType.String);
            else
                parameters.Add("@SkillIds", dto.SkillIds, DbType.String);

            await conn.OpenAsync();

            var result = await conn.QueryFirstOrDefaultAsync<int?>(
                "PR_UpdateJob",
                parameters,
                commandType: CommandType.StoredProcedure);

            // If SP returns 1 => success, otherwise null or negative signal => fail
            return result.HasValue && result.Value == 1;
        }


        /// Changes job status and logs reason/selected candidate in history.
        /// Returns true on success.
        public async Task<bool> ChangeJobStatusAsync(
            int jobId,
            int statusId,
            string reason,
            int? selectedCandidateId,
            int changedBy)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@JobId", jobId, DbType.Int32);
            parameters.Add("@StatusId", statusId, DbType.Int32);
            parameters.Add("@Reason", reason, DbType.String);
            parameters.Add("@SelectedCandidateId", selectedCandidateId, DbType.Int32);
            parameters.Add("@ChangedBy", changedBy, DbType.Int32);

            await conn.OpenAsync();

            var result = await conn.QueryFirstOrDefaultAsync<int?>(
                "PR_Jobs_ChangeStatus",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result.HasValue && result.Value == 1;
        }

    }
}
