using Dapper;
using Microsoft.Data.SqlClient;
using api.Models;
using System.Data;
namespace api.Repositories
{
    public class ApplicationRepository
    {
        private readonly string _connectionString;
        public ApplicationRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnectionString");
        }

        public async Task<(List<ApplicationDto> Items, int TotalCount)> GetAllApplicationsPagedAsync(
            int pageNumber = 1,
            int pageSize = 20,
            int? jobId = null,
            int? statusId = null,
            string searchText = null,
            string sortBy = "applied_at",
            string sortDir = "DESC")
        {
            using var conn = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@PageNumber", pageNumber, DbType.Int32);
            parameters.Add("@PageSize", pageSize, DbType.Int32);
            parameters.Add("@JobId", jobId, DbType.Int32);
            parameters.Add("@StatusId", statusId, DbType.Int32);
            parameters.Add("@SearchText", searchText, DbType.String);
            parameters.Add("@SortBy", sortBy, DbType.String);
            parameters.Add("@SortDir", sortDir, DbType.String);

            await conn.OpenAsync();

            var rows = await conn.QueryAsync<ApplicationDto>(
                "PR_Applications_GetAllApplicationsPaged",
                parameters,
                commandType: CommandType.StoredProcedure);

            var list = rows.ToList();
            int total = list.Any() ? list[0].TotalCount : 0;
            return (list, total);
        }

        public async Task<ApplicationDetailDto> GetApplicationByIdAsync(int applicationId)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@ApplicationId", applicationId, DbType.Int32);

            await conn.OpenAsync();

            var result = await conn.QueryFirstOrDefaultAsync<ApplicationDetailDto>(
                "PR_Applications_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }

        /// Creates a new application for a candidate and job.
        /// Returns the created application basic details.
        public async Task<ApplicationCreatedDto> CreateApplicationAsync(ApplicationCreateRequest request)
        {
            using var conn = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@JobId", request.JobId, DbType.Int32);
            parameters.Add("@CandidateId", request.CandidateId, DbType.Int32);
            parameters.Add("@StatusId", request.StatusId, DbType.Int32);
            parameters.Add("@Notes", request.Notes, DbType.String);
            parameters.Add("@CreatedBy", request.CreatedBy, DbType.Int32);

            await conn.OpenAsync();

            try
            {
                var created = await conn.QueryFirstOrDefaultAsync<ApplicationCreatedDto>(
                    "PR_Applications_Create",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return created;
            }
            catch (SqlException ex) when (ex.Number == 51001 || ex.Number == 51002 || ex.Number == 51003)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }


        /// Changes application status and logs reason in rec_application_status_history.
        /// Returns true on success.
        public async Task<bool> ChangeApplicationStatusAsync(
            int applicationId,
            int statusId,
            string reason,
            int changedBy)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@ApplicationId", applicationId, DbType.Int32);
            parameters.Add("@StatusId", statusId, DbType.Int32);
            parameters.Add("@Reason", reason, DbType.String);
            parameters.Add("@ChangedBy", changedBy, DbType.Int32);

            await conn.OpenAsync();

            try
            {
                var result = await conn.QueryFirstOrDefaultAsync<int?>(
                    "PR_Applications_ChangeStatus",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result.HasValue && result.Value == 1;
            }
            catch (SqlException ex) when (ex.Number == 52001)
            {
                throw new KeyNotFoundException(ex.Message, ex);
            }
        }

        /// Marks application as joined and creates employee record.
        /// Returns true on success.
        public async Task<bool> MarkApplicationJoinedAsync(int applicationId, ApplicationJoiningRequest request)
        {
            using var conn = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@ApplicationId", applicationId, DbType.Int32);
            parameters.Add("@JoiningDate", request.JoiningDate.Date, DbType.Date);
            parameters.Add("@EmployeeNo", request.EmployeeNo, DbType.String);
            parameters.Add("@DesignationTitle", request.DesignationTitle, DbType.String);
            parameters.Add("@EmploymentType", request.EmploymentType, DbType.String);
            parameters.Add("@EmploymentStatusId", request.EmploymentStatusId, DbType.Int32);
            parameters.Add("@CreatedBy", request.CreatedBy, DbType.Int32);

            await conn.OpenAsync();

            try
            {
                var result = await conn.QueryFirstOrDefaultAsync<int?>(
                    "PR_Applications_MarkJoined",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result.HasValue && result.Value == 1;
            }
            catch (SqlException ex) when (ex.Number == 58001 || ex.Number == 58002 || ex.Number == 58003)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }
    }
}
