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
    public partial class CustomersForm : Form
    {
        // MICROSOFT PATTERN: DataAdapter + BindingSource
        private DataTable dataTable = new DataTable();
        private SqlDataAdapter dataAdapter;
        private BindingSource bindingSource = new BindingSource();

        public CustomersForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // 1. DataAdapter (Microsoft Learn pattern)
                string sql = "SELECT * FROM Customers ORDER BY LastName";
                dataAdapter = new SqlDataAdapter(sql, DBHelper.GetConnection());

                // 2. Auto-generate INSERT, UPDATE, DELETE
                SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(dataAdapter);

                // 3. Fill DataTable
                dataTable.Clear();
                dataAdapter.Fill(dataTable);

                // 4. Setup BindingSource
                bindingSource.DataSource = dataTable;

                // 5. Bind to DataGridView
                dgvCustomers.DataSource = bindingSource;

                // 6. Bind to TextBoxes
                txtFirstName.DataBindings.Add("Text", bindingSource, "FirstName");
                txtLastName.DataBindings.Add("Text", bindingSource, "LastName");
                txtPhone.DataBindings.Add("Text", bindingSource, "Phone");
                txtEmail.DataBindings.Add("Text", bindingSource, "Email");

                lblStatus.Text = $"Customers: {dataTable.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // CRUD BUTTONS
        private void btnNew_Click(object sender, EventArgs e)
        {
            bindingSource.AddNew();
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

            if (MessageBox.Show("Delete customer?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bindingSource.RemoveCurrent();
                dataAdapter.Update(dataTable);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {

        }

        private void btnNew_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {

        }
    }
}