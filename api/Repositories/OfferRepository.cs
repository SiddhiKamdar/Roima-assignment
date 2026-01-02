using api.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace api.Repositories
{
    public class OfferRepository
    {
        private readonly string _connectionString;

        public OfferRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnectionString");
        }

        /// Creates an offer for an application (one per application).
        public async Task<OfferDto> CreateOfferAsync(OfferCreateRequest request)
        {
            using var conn = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@ApplicationId", request.ApplicationId, DbType.Int32);
            parameters.Add("@CtcAnnual", request.CtcAnnual, DbType.Decimal);
            parameters.Add("@Currency", request.Currency, DbType.String);
            parameters.Add("@StatusId", request.StatusId, DbType.Int32);
            parameters.Add("@LetterUrl", request.LetterUrl, DbType.String);

            await conn.OpenAsync();

            try
            {
                var created = await conn.QueryFirstOrDefaultAsync<OfferDto>(
                    "PR_Offers_Create",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return created;
            }
            catch (SqlException ex) when (ex.Number == 56001 || ex.Number == 56002 || ex.Number == 56003)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }

        /// Changes offer status using lkp_statuses (is_for_offer = 1).
        /// Returns true on success.
        public async Task<bool> ChangeOfferStatusAsync(int offerId, int statusId, int changedBy)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@OfferId", offerId, DbType.Int32);
            parameters.Add("@StatusId", statusId, DbType.Int32);
            parameters.Add("@ChangedBy", changedBy, DbType.Int32);

            await conn.OpenAsync();

            try
            {
                var result = await conn.QueryFirstOrDefaultAsync<int?>(
                    "PR_Offers_ChangeStatus",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result.HasValue && result.Value == 1;
            }
            catch (SqlException ex) when (ex.Number == 57001 || ex.Number == 57002)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }
    }
}
