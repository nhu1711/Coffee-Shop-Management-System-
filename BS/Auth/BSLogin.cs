using System;
using System.Data;
using CoffeeShopManagement.DB;
using CoffeeShopManagement.Models.DTO;
using CoffeeShopManagement.Utils;

namespace CoffeeShopManagement.BS.Auth
{
    public class BSLogin
    {
        DBLogin dbLogin = new DBLogin();

        public UserLoginInfo Login(string username, string rawPassword, string roleName)
        {
            string passwordHash = HashHelper.ComputeSha256(rawPassword);
            DataSet ds = dbLogin.GetUserByLogin(username, passwordHash, roleName);

            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return null;

            DataRow row = ds.Tables[0].Rows[0];

            return new UserLoginInfo
            {
                UserId = Convert.ToInt32(row["UserID"]),
                Username = row["Username"].ToString(),
                FullName = row["FullName"].ToString(),
                RoleName = row["RoleName"].ToString(),
                Email = row["Email"]?.ToString(),
                Phone = row["Phone"]?.ToString(),
                IsActive = Convert.ToBoolean(row["IsActive"])
            };
        }
    }
}