using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;


namespace AirlineReservation
{
    public partial class frmSearch : Form
    {
        public frmSearch()
        {
            InitializeComponent();
        }

        private void frmSearch_Load(object sender, EventArgs e)
        {
            var cities = new List<string>
    {
        "Toronto, Canada", "Vancouver, Canada", "Calgary, Canada",
        "Montreal, Canada", "Ottawa, Canada", "Edmonton, Canada"
    };


            cmbDepartureCity.Items.Clear();
            cmbDestinationCity.Items.Clear();

            dtpDepartureDate.MinDate = DateTime.Today;

            cmbDepartureCity.Items.AddRange(cities.ToArray());
            cmbDestinationCity.Items.AddRange(cities.ToArray());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cmbDepartureCity.SelectedItem == null || cmbDestinationCity.SelectedItem == null)
            {
                MessageBox.Show("Please select both departure and destination cities.");
                return;
            }

            if (cmbDepartureCity.SelectedItem.ToString() == cmbDestinationCity.SelectedItem.ToString())
            {
                MessageBox.Show("Departure and destination cities cannot be the same. Please select different cities.");
                return;
            }


            string departureCity = cmbDepartureCity.SelectedItem.ToString();
            string destinationCity = cmbDestinationCity.SelectedItem.ToString();
            string departureDate = dtpDepartureDate.Value.ToString("yyyy-MM-dd");

            //    string connectionString = @"Data Source=E:\College\Semester 4\PRG455\Final Project\AirlineReservation\AirlineReservation\bin\Debug\AirlineReservation.db;Version=3;";




            // Dynamically construct the database path

            string dbPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AirlineReservation.db");
            string connectionString = $"Data Source={dbPath}; Version=3;";



            string query = "SELECT FlightID, DepartureCity, DestinationCity, DepartureDate, ArrivalDate, DepartureTime, ArrivalTime, PriceFirstClass, PriceCoach FROM FlightRecords WHERE DepartureCity=@DepartureCity AND DestinationCity=@DestinationCity AND DepartureDate=@DepartureDate";

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {

                        cmd.Parameters.AddWithValue("@DepartureCity", departureCity);
                        cmd.Parameters.AddWithValue("@DestinationCity", destinationCity);
                        cmd.Parameters.AddWithValue("@DepartureDate", departureDate);

                        using (SQLiteDataAdapter da = new SQLiteDataAdapter(cmd))
                        {
                            DataSet ds = new DataSet();
                            da.Fill(ds, "Flights");

                            if (ds.Tables["Flights"].Rows.Count == 0)
                            {
                                MessageBox.Show("No flights found in this date.");
                            }
                            else
                            {
                                dgvFlights.DataSource = ds.Tables["Flights"];
                                dgvFlights.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void btnBookFlight_Click(object sender, EventArgs e)
        {
            if (dgvFlights.SelectedRows.Count > 0)
            {

                int selectedFlightID = Convert.ToInt32(dgvFlights.SelectedRows[0].Cells["FlightID"].Value);

                frmPurchase purchaseForm = new frmPurchase(selectedFlightID, this);

                purchaseForm.ShowDialog();

            }
            else
            {
                MessageBox.Show("Please select a flight to book.");
            }
        }
    }
}
