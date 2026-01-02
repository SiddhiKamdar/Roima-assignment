using api.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace api.Repositories
{
    public class InterviewRoundRepository
    {
        private readonly string _connectionString;

        public InterviewRoundRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnectionString");
        }

        /// Creates a new interview round for an application and assigns panel members.
        public async Task<InterviewRoundCreatedDto> CreateInterviewRoundAsync(InterviewRoundCreateRequest request)
        {
            using var conn = new SqlConnection(_connectionString);

            var panelTable = new DataTable();
            panelTable.Columns.Add("UserId", typeof(int));
            panelTable.Columns.Add("Role", typeof(string));

            if (request.PanelMembers != null)
            {
                foreach (var member in request.PanelMembers)
                {
                    panelTable.Rows.Add(member.UserId, member.Role);
                }
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ApplicationId", request.ApplicationId, DbType.Int32);
            parameters.Add("@RoundNo", request.RoundNo, DbType.Int32);
            parameters.Add("@RoundType", request.RoundType, DbType.String);
            parameters.Add("@ScheduledStart", request.ScheduledStart, DbType.DateTime2);
            parameters.Add("@ScheduledEnd", request.ScheduledEnd, DbType.DateTime2);
            parameters.Add("@LocationOrLink", request.LocationOrLink, DbType.String);
            parameters.Add("@CreatedBy", request.CreatedBy, DbType.Int32);
            parameters.Add("@PanelMembers", panelTable.AsTableValuedParameter("TVP_InterviewPanel"));

            await conn.OpenAsync();

            try
            {
                var created = await conn.QueryFirstOrDefaultAsync<InterviewRoundCreatedDto>(
                    "PR_InterviewRounds_Create",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return created;
            }
            catch (SqlException ex) when (ex.Number == 53001 || ex.Number == 53002)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }

        /// Gets all interview rounds for an application with panel summary.
        public async Task<List<InterviewRoundListItemDto>> GetRoundsByApplicationAsync(int applicationId)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@ApplicationId", applicationId, DbType.Int32);

            await conn.OpenAsync();

            var rows = await conn.QueryAsync<InterviewRoundListItemDto>(
                "PR_InterviewRounds_GetByApplication",
                parameters,
                commandType: CommandType.StoredProcedure);

            return rows.ToList();
        }

        /// Changes interview round status (Scheduled, Completed, Cancelled, NoShow, etc.).
        /// Returns true on success.
        public async Task<bool> ChangeRoundStatusAsync(int roundId, string status, int changedBy)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@RoundId", roundId, DbType.Int32);
            parameters.Add("@Status", status, DbType.String);
            parameters.Add("@ChangedBy", changedBy, DbType.Int32);

            await conn.OpenAsync();

            try
            {
                var result = await conn.QueryFirstOrDefaultAsync<int?>(
                    "PR_InterviewRounds_ChangeStatus",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result.HasValue && result.Value == 1;
            }
            catch (SqlException ex) when (ex.Number == 54001)
            {
                throw new KeyNotFoundException(ex.Message, ex);
            }
        }

        /// Creates feedback for an interview round from a specific interviewer.
        public async Task<InterviewFeedbackDto> CreateFeedbackAsync(InterviewFeedbackCreateRequest request)
        {
            using var conn = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@RoundId", request.RoundId, DbType.Int32);
            parameters.Add("@UserId", request.UserId, DbType.Int32);
            parameters.Add("@OverallRating", request.OverallRating, DbType.Byte);
            parameters.Add("@Comments", request.Comments, DbType.String);

            await conn.OpenAsync();

            try
            {
                var created = await conn.QueryFirstOrDefaultAsync<InterviewFeedbackDto>(
                    "PR_InterviewFeedbacks_Create",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return created;
            }
            catch (SqlException ex) when (ex.Number == 55001 || ex.Number == 55002)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }
    }
}
