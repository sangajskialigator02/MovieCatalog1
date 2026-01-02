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
    public partial class MoviesForm : Form
    {
        private DataTable dataTable = new DataTable();
        private SqlDataAdapter dataAdapter;
        private BindingSource bindingSource = new BindingSource();

        public MoviesForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // DataAdapter pattern
                string sql = "SELECT * FROM Movies ORDER BY Title";
                dataAdapter = new SqlDataAdapter(sql, DBHelper.GetConnection());
                new SqlCommandBuilder(dataAdapter);

                dataTable.Clear();
                dataAdapter.Fill(dataTable);
                bindingSource.DataSource = dataTable;

                dgvMovies.DataSource = bindingSource;

                // Bindings
                txtTitle.DataBindings.Add("Text", bindingSource, "Title");
                txtYear.DataBindings.Add("Text", bindingSource, "Year");
                txtGenre.DataBindings.Add("Text", bindingSource, "Genre");
                txtDirector.DataBindings.Add("Text", bindingSource, "Director");
                txtPrice.DataBindings.Add("Text", bindingSource, "RentalPrice");
                chkInStock.DataBindings.Add("Checked", bindingSource, "InStock");

                lblStatus.Text = $"Movies: {dataTable.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // BUTTON HANDLERS (isti kao Customers)
        private void btnNew_Click(object sender, EventArgs e)
        {
            bindingSource.AddNew();
            DataRowView row = (DataRowView)bindingSource.Current;
            row["RentalPrice"] = 2.50m;
            row["InStock"] = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bindingSource.EndEdit();
                dataAdapter.Update(dataTable);
                MessageBox.Show("Saved!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null) return;

            DataRowView row = (DataRowView)bindingSource.Current;
            if (!(bool)row["InStock"])
            {
                MessageBox.Show("Movie is rented! Cannot delete.");
                return;
            }

            if (MessageBox.Show("Delete movie?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bindingSource.RemoveCurrent();
                dataAdapter.Update(dataTable);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}