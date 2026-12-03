using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace Login_and_Register
{
    public class User
    {
        private static string myConn = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

        public int UserId { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }

        private const string LoginQuery = "SELECT UserId, Username, Password, Role FROM Users WHERE Username = @Username";
        private const string UsernameExistsQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
        private const string InsertQuery = "INSERT INTO Users(Username, Password, Role) VALUES (@Username, @Password, @Role)";

        public static User ValidateLogin(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(LoginQuery, con))
            {
                com.Parameters.AddWithValue("@Username", username);
                con.Open();
                using (SqlDataReader dr = com.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        string storedHash = dr["Password"].ToString();
                        if (storedHash == HashPassword(password))
                        {
                            return new User
                            {
                                UserId = (int)dr["UserId"],
                                Username = dr["Username"].ToString(),
                                Role = dr["Role"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static bool UsernameExists(string username)
        {
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(UsernameExistsQuery, con))
            {
                com.Parameters.AddWithValue("@Username", username);
                con.Open();
                return (int)com.ExecuteScalar() > 0;
            }
        }

        public static bool RegisterUser(string username, string password, string role)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(InsertQuery, con))
            {
                com.Parameters.AddWithValue("@Username", username);
                com.Parameters.AddWithValue("@Password", HashPassword(password));
                com.Parameters.AddWithValue("@Role", role);
                con.Open();
                rows = com.ExecuteNonQuery();
            }
            return rows > 0;
        }

        private static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
