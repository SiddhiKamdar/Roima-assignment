using Dapper;
using Microsoft.Data.SqlClient;
using api.Models;
using System.Data;

namespace api.Repositories
{
    public class AuthRepository
    {
        private readonly string _connectionString;

        public AuthRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnectionString");
        }

        /// Registers a new user in sys_users and assigns roles via sys_user_roles.
        /// Returns the created user with role names.

        public async Task<UserDto> RegisterUserAsync(RegisterRequest request, string passwordHash)
        {
            using var conn = new SqlConnection(_connectionString);

            var tvp = new DataTable();
            tvp.Columns.Add("Id", typeof(int));
            if (request.RoleIds != null)
            {
                foreach (var id in request.RoleIds.Distinct())
                {
                    tvp.Rows.Add(id);
                }
            }

            var parameters = new DynamicParameters();
            parameters.Add("@FullName", request.FullName, DbType.String);
            parameters.Add("@Email", request.Email, DbType.String);
            parameters.Add("@PasswordHash", passwordHash, DbType.String);
            parameters.Add("@RoleIds", tvp.AsTableValuedParameter("TVP_IntList"));

            await conn.OpenAsync();

            try
            {
                var lookup = new Dictionary<int, UserDto>();

                var rows = await conn.QueryAsync<UserDto, string, UserDto>(
                    "PR_Users_Register",
                    (user, roleName) =>
                    {
                        if (!lookup.TryGetValue(user.UserId, out var existing))
                        {
                            existing = user;
                            existing.Roles = new List<string>();
                            lookup.Add(existing.UserId, existing);
                        }

                        if (!string.IsNullOrEmpty(roleName) && !existing.Roles.Contains(roleName))
                        {
                            existing.Roles.Add(roleName);
                        }

                        return existing;
                    },
                    parameters,
                    splitOn: "RoleName",
                    commandType: CommandType.StoredProcedure);

                return lookup.Values.FirstOrDefault();
            }
            catch (SqlException ex) when (ex.Number == 50010)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }


        /// Gets a user by email including password hash and roles.
        /// Used for login password verification.

        public async Task<(int? UserId, string FullName, string Email, string PasswordHash, List<string> Roles)>
            GetUserByEmailAsync(string email)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@Email", email, DbType.String);

            await conn.OpenAsync();

            var rows = await conn.QueryAsync<dynamic>(
                "PR_Users_GetByEmail",
                parameters,
                commandType: CommandType.StoredProcedure);

            int? userId = null;
            string fullName = null;
            string passwordHash = null;
            string emailOut = null;
            var roles = new List<string>();

            foreach (var row in rows)
            {
                userId ??= (int)row.UserId;
                fullName ??= (string)row.FullName;
                emailOut ??= (string)row.Email;
                passwordHash ??= (string)row.PasswordHash;

                string roleName = row.RoleName;
                if (!string.IsNullOrEmpty(roleName) && !roles.Contains(roleName))
                    roles.Add(roleName);
            }

            if (userId == null)
            {
                return (null, null, null, null, new List<string>());
            }

            return (userId, fullName, emailOut, passwordHash, roles);
        }
    }
}
