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

            // wire designer "New" button (button1) to your handler
            this.button1.Click += this.btnNew_Click;

            LoadData();
            SetupBindings();
        }

        private void LoadData()
        {
            try
            {
                // remove ORDER BY from SELECT so SqlCommandBuilder can generate commands reliably
                string sql = "SELECT * FROM Movies";
                dataAdapter = new SqlDataAdapter(sql, DBHelper.GetConnection());

                // ensure schema (primary key) is loaded so commands are generated correctly
                dataAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                // keep a reference to builder while generating commands (optional but clearer)
                var cb = new SqlCommandBuilder(dataAdapter);

                dataTable.Clear();
                dataAdapter.Fill(dataTable);
                bindingSource.DataSource = dataTable;

                // keep UI sorted
                bindingSource.Sort = "Title";

                dgvMovies.DataSource = bindingSource;
                lblStatus.Text = $"Movies: {dataTable.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void SetupBindings()
        {
            txtTitle.DataBindings.Add("Text", bindingSource, "Title", true, DataSourceUpdateMode.OnPropertyChanged);
            txtYear.DataBindings.Add("Text", bindingSource, "Year", true, DataSourceUpdateMode.OnPropertyChanged);
            txtGenre.DataBindings.Add("Text", bindingSource, "Genre", true, DataSourceUpdateMode.OnPropertyChanged);
            txtDirector.DataBindings.Add("Text", bindingSource, "Director", true, DataSourceUpdateMode.OnPropertyChanged);
            txtPrice.DataBindings.Add("Text", bindingSource, "RentalPrice", true, DataSourceUpdateMode.OnPropertyChanged);
            chkInStock.DataBindings.Add("Checked", bindingSource, "InStock", true, DataSourceUpdateMode.OnPropertyChanged);
        }
        // BUTTON HANDLERS (isti kao Customers)
        private void btnNew_Click(object sender, EventArgs e)
        {
            bindingSource.AddNew();

            DataRowView row = (DataRowView)bindingSource.Current;

            // Default vrijednosti
            row["Title"] = "";
            row["Year"] = DateTime.Now.Year;
            row["Genre"] = "";
            row["Director"] = "";
            row["RentalPrice"] = 2.50m;
            row["InStock"] = true;

            txtTitle.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Force controls to validate and push values to the binding source
                this.Validate();
                bindingSource.EndEdit();

                // Debug info to inspect why there are no changes
                System.Diagnostics.Debug.WriteLine("---- Save diagnostics ----");
                System.Diagnostics.Debug.WriteLine("InsertCommand: " + (dataAdapter.InsertCommand?.CommandText ?? "null"));

                var changes = dataTable.GetChanges();
                System.Diagnostics.Debug.WriteLine("GetChanges is null: " + (changes == null));

                System.Diagnostics.Debug.WriteLine("DataTable row count: " + dataTable.Rows.Count);
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    var r = dataTable.Rows[i];
                    System.Diagnostics.Debug.WriteLine($"Row[{i}] State={r.RowState}, MovieID={r["MovieID"]}, Title={r["Title"]}");
                }

                if (changes == null)
                {
                    MessageBox.Show("No changes to save. See Output window for row states.");
                    return;
                }

                int rows = dataAdapter.Update(dataTable);
                ReloadData();

                MessageBox.Show($"Movie saved successfully! Rows affected: {rows}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving movie: " + ex.Message);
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
        private void ReloadData()
        {
            dataTable.Clear();
            dataAdapter.Fill(dataTable);
            lblStatus.Text = $"Movies: {dataTable.Rows.Count}";
        }
      
        private void btnRefresh_Click(object sender, EventArgs e)
            {
            ReloadData();
        }   
    
        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
