using System.Data;
using System.Data.SqlClient;

namespace CoffeeShopManagement.DB
{
    public class DBLogin
    {
        DBMain db = new DBMain();

        public DataSet GetUserByLogin(string username, string passwordHash, string roleName)
        {
            string sql = @"
                SELECT u.UserID, u.Username, u.FullName, u.Email, u.Phone, u.IsActive, r.RoleName
                FROM Users u
                JOIN Roles r ON u.RoleID = r.RoleID
                WHERE u.Username = @Username
                  AND u.PasswordHash = @PasswordHash
                  AND r.RoleName = @RoleName
                  AND u.IsActive = 1";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@RoleName", roleName)
            };

            return db.ExecuteQueryDataSet(sql, CommandType.Text, parameters);
        }
    }
}