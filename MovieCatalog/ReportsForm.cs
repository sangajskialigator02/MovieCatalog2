using Microsoft.Reporting.WinForms;
using System;
using System.Data;
using System.Windows.Forms;

namespace MovieCatalog
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadReport();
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

        private void LoadReport()
        {
            // RDLC expects these fields: RentalID, CustomerID, MovieID, RentalDate, ReturnDate, TotalAmount
            string sql = @"
    SELECT r.RentalID,
           r.CustomerID,
           r.MovieID,
           r.RentalDate,
           r.ReturnDate,
           (m.RentalPrice * DATEDIFF(day, r.RentalDate, ISNULL(r.ReturnDate, GETDATE()))) AS TotalAmount
    FROM Rentals r
    JOIN Movies m ON r.MovieID = m.MovieID";

            try
            {
                DataTable dt = DBHelper.GetData(sql);

                // Clear previous data sources to avoid duplicates / null reference issues
                reportViewer1.LocalReport.DataSources.Clear();

                // Ensure the embedded resource name matches the actual resource in the project.
                // Override any value set in the designer to the correct resource name here.
                reportViewer1.LocalReport.ReportEmbeddedResource = "MovieCatalog.RentalsReport.rdlc";

                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("RentalsDataSet", dt));

                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load report: " + ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}