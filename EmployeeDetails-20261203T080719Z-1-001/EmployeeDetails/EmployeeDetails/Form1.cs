using System;
using System.Windows.Forms;

namespace Login_and_Register
{
    public partial class Form1 : Form
    {
        Game game = new Game();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvGames.DataSource = game.GetGames();
        }

        private bool TryReadGameFromFields(out Game result)
        {
            result = null;

            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtGenre.Text) ||
                string.IsNullOrWhiteSpace(txtPlatform.Text))
            {
                MessageBox.Show("Title, Genre and Platform are required");
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Price must be a number greater than 0");
                return false;
            }

            if (!int.TryParse(txtStockQuantity.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Stock Quantity must be a whole number of 0 or more");
                return false;
            }

            if (!int.TryParse(txtReleaseYear.Text, out int releaseYear) || releaseYear < 1970 || releaseYear > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Release Year is not valid");
                return false;
            }

            result = new Game
            {
                Title = txtTitle.Text.Trim(),
                Genre = txtGenre.Text.Trim(),
                Platform = txtPlatform.Text.Trim(),
                Price = price,
                StockQuantity = stock,
                ReleaseYear = releaseYear
            };
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadGameFromFields(out Game newGame))
                return;

            var success = game.InsertGame(newGame);
            dgvGames.DataSource = game.GetGames();
            ClearControls();
            if (success)
                MessageBox.Show("Game has been added successfully");
            else
                MessageBox.Show("Error occured. Please try again...");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGameId.Text))
            {
                MessageBox.Show("Select a game from the grid first");
                return;
            }

            if (!TryReadGameFromFields(out Game updatedGame))
                return;

            updatedGame.GameId = int.Parse(txtGameId.Text);

            var success = game.UpdateGame(updatedGame);
            dgvGames.DataSource = game.GetGames();
            ClearControls();
            if (success)
                MessageBox.Show("Game has been updated successfully");
            else
                MessageBox.Show("Error occured. Please try again...");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGameId.Text))
            {
                MessageBox.Show("Select a game from the grid first");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this game?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            var success = game.DeleteGame(int.Parse(txtGameId.Text));
            dgvGames.DataSource = game.GetGames();
            ClearControls();
            if (success)
                MessageBox.Show("Game has been deleted successfully");
            else
                MessageBox.Show("Error occured. Please try again...");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dgvGames.DataSource = game.SearchGames(txtSearch.Text.Trim());
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            dgvGames.DataSource = game.GetGames();
        }

        private void ClearControls()
        {
            txtGameId.Text = "";
            txtTitle.Text = "";
            txtGenre.Text = "";
            txtPlatform.Text = "";
            txtPrice.Text = "";
            txtStockQuantity.Text = "";
            txtReleaseYear.Text = "";
        }

        private void dgvGames_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dgvGames.Rows[e.RowIndex];
            txtGameId.Text = row.Cells["GameId"].Value.ToString();
            txtTitle.Text = row.Cells["Title"].Value.ToString();
            txtGenre.Text = row.Cells["Genre"].Value.ToString();
            txtPlatform.Text = row.Cells["Platform"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtStockQuantity.Text = row.Cells["StockQuantity"].Value.ToString();
            txtReleaseYear.Text = row.Cells["ReleaseYear"].Value.ToString();
        }
    }
}
