using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Login_and_Register
{
    class Game
    {
        private static string myConn = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

        public int GameId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Platform { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int ReleaseYear { get; set; }

        private const string SelectQuery = "SELECT * FROM Games ORDER BY GameId";
        private const string SearchQuery = "SELECT * FROM Games WHERE Title LIKE @Keyword OR Genre LIKE @Keyword OR Platform LIKE @Keyword ORDER BY GameId";
        private const string InsertQuery = "INSERT INTO Games(Title, Genre, Platform, Price, StockQuantity, ReleaseYear) VALUES (@Title, @Genre, @Platform, @Price, @StockQuantity, @ReleaseYear)";
        private const string UpdateQuery = "UPDATE Games SET Title=@Title, Genre=@Genre, Platform=@Platform, Price=@Price, StockQuantity=@StockQuantity, ReleaseYear=@ReleaseYear WHERE GameId=@GameId";
        private const string DeleteQuery = "DELETE FROM Games WHERE GameId=@GameId";

        public DataTable GetGames()
        {
            var datatable = new DataTable();
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(SelectQuery, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(com))
            {
                adapter.Fill(datatable);
            }
            return datatable;
        }

        public DataTable SearchGames(string keyword)
        {
            var datatable = new DataTable();
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(SearchQuery, con))
            {
                com.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                using (SqlDataAdapter adapter = new SqlDataAdapter(com))
                {
                    adapter.Fill(datatable);
                }
            }
            return datatable;
        }

        public bool InsertGame(Game game)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(InsertQuery, con))
            {
                AddGameParameters(com, game);
                con.Open();
                rows = com.ExecuteNonQuery();
            }
            return rows > 0;
        }

        public bool UpdateGame(Game game)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(UpdateQuery, con))
            {
                AddGameParameters(com, game);
                com.Parameters.AddWithValue("@GameId", game.GameId);
                con.Open();
                rows = com.ExecuteNonQuery();
            }
            return rows > 0;
        }

        public bool DeleteGame(int gameId)
        {
            int rows;
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(DeleteQuery, con))
            {
                com.Parameters.AddWithValue("@GameId", gameId);
                con.Open();
                rows = com.ExecuteNonQuery();
            }
            return rows > 0;
        }

        private static void AddGameParameters(SqlCommand com, Game game)
        {
            com.Parameters.AddWithValue("@Title", game.Title);
            com.Parameters.AddWithValue("@Genre", game.Genre);
            com.Parameters.AddWithValue("@Platform", game.Platform);
            com.Parameters.AddWithValue("@Price", game.Price);
            com.Parameters.AddWithValue("@StockQuantity", game.StockQuantity);
            com.Parameters.AddWithValue("@ReleaseYear", game.ReleaseYear);
        }
    }
}
