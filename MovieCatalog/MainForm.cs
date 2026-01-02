using MovieCatalog;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms;

namespace VMovieCatalog
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            Text = "Movie Catalog";
            Width = 800;
            Height = 600;
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            new CustomersForm().ShowDialog();
        }

        private void btnMovies_Click(object sender, EventArgs e)
        {
            new MoviesForm().ShowDialog();
        }

        private void btnRentals_Click(object sender, EventArgs e)
        {
            new RentalsForm().ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportsForm().ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRentals_Click_1(object sender, EventArgs e)
        {

        }

        private void btnReports_Click_1(object sender, EventArgs e)
        {

        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {

        }
    }
}