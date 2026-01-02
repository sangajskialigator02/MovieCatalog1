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
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace MovieCatalog
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void LoadReport()
        {
            try
            {
                // Get data
                string sql = @"
                    SELECT c.FirstName + ' ' + c.LastName AS Customer,
                           m.Title AS Movie, m.Genre, r.RentalDate, r.ReturnDate,
                           m.RentalPrice, DATEDIFF(day, r.RentalDate, 
                           ISNULL(r.ReturnDate, GETDATE())) AS Days
                    FROM Rentals r
                    JOIN Customers c ON r.CustomerID = c.CustomerID
                    JOIN Movies m ON r.MovieID = m.MovieID";

                DataTable dt = DBHelper.GetData(sql);

                // SSRS Report
                reportViewer1.LocalReport.ReportEmbeddedResource =
                    "VideoRental.Reports.RentalsReport.rdlc";

                reportViewer1.LocalReport.DataSources.Add(
                    new ReportDataSource("RentalsDataSet", dt));

                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            reportViewer1.PrintDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadReport();
        }
    }
}