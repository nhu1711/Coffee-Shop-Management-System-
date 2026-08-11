using System.Security.Cryptography;
using System.Text;

namespace CoffeeShopManagement.Utils
{
    public static class HashHelper
    {
        public static string ComputeSha256(string rawText)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawText));
                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}