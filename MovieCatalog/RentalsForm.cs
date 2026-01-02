using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MovieCatalog
{
    public partial class RentalsForm : Form
    {
        public RentalsForm()
        {
            InitializeComponent();
            LoadCustomers();
            LoadAvailableMovies();
            LoadRentals();
        }

        private void LoadCustomers()
        {
            DataTable dt = DBHelper.GetData(
                "SELECT CustomerID, FirstName + ' ' + LastName AS Name FROM Customers");
            cmbCustomers.DataSource = dt;
            cmbCustomers.DisplayMember = "Name";
            cmbCustomers.ValueMember = "CustomerID";
        }

        private void LoadAvailableMovies()
        {
            DataTable dt = DBHelper.GetData(
                "SELECT MovieID, Title FROM Movies WHERE InStock = 1");
            cmbMovies.DataSource = dt;
            cmbMovies.DisplayMember = "Title";
            cmbMovies.ValueMember = "MovieID";
        }

        private void LoadRentals()
        {
            string sql = @"
                SELECT r.RentalID, c.FirstName + ' ' + c.LastName AS Customer,
                       m.Title AS Movie, r.RentalDate, r.ReturnDate
                FROM Rentals r
                JOIN Customers c ON r.CustomerID = c.CustomerID
                JOIN Movies m ON r.MovieID = m.MovieID
                ORDER BY r.RentalDate DESC";

            dgvRentals.DataSource = DBHelper.GetData(sql);
            lblStatus.Text = $"Rentals: {dgvRentals.Rows.Count}";
        }

        // BUTTON: Rent Movie
        private void btnRent_Click(object sender, EventArgs e)
        {
            if (cmbCustomers.SelectedValue == null || cmbMovies.SelectedValue == null)
            {
                MessageBox.Show("Select customer and movie!");
                return;
            }

            try
            {
                int customerId = (int)cmbCustomers.SelectedValue;
                int movieId = (int)cmbMovies.SelectedValue;

                // 1. Add rental
                string sql = "INSERT INTO Rentals (CustomerID, MovieID) VALUES (@cid, @mid)";
                SqlParameter[] parameters = {
                    new SqlParameter("@cid", customerId),
                    new SqlParameter("@mid", movieId)
                };
                DBHelper.ExecuteNonQuery(sql, parameters);

                // 2. Mark movie as rented
                DBHelper.ExecuteNonQuery(
                    "UPDATE Movies SET InStock = 0 WHERE MovieID = @mid",
                    new SqlParameter[] { new SqlParameter("@mid", movieId) });

                // 3. Refresh
                LoadAvailableMovies();
                LoadRentals();

                MessageBox.Show("Movie rented!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // BUTTON: Return Movie
        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvRentals.CurrentRow == null)
            {
                MessageBox.Show("Select a rental!");
                return;
            }

            try
            {
                int rentalId = (int)dgvRentals.CurrentRow.Cells["RentalID"].Value;

                // 1. Get movie ID from rental
                DataTable dt = DBHelper.GetData(
                    $"SELECT MovieID FROM Rentals WHERE RentalID = {rentalId}");
                int movieId = (int)dt.Rows[0]["MovieID"];

                // 2. Mark as returned
                DBHelper.ExecuteNonQuery(
                    "UPDATE Rentals SET ReturnDate = GETDATE() WHERE RentalID = @rid",
                    new SqlParameter[] { new SqlParameter("@rid", rentalId) });

                // 3. Mark movie as available
                DBHelper.ExecuteNonQuery(
                    "UPDATE Movies SET InStock = 1 WHERE MovieID = @mid",
                    new SqlParameter[] { new SqlParameter("@mid", movieId) });

                // 4. Refresh
                LoadAvailableMovies();
                LoadRentals();

                MessageBox.Show("Movie returned!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadAvailableMovies();
            LoadRentals();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}