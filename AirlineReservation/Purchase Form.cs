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
    public partial class frmPurchase : Form
    {

        private int flightID;
        private SQLiteConnection conn;


        // Updated to dynamically build the connection string

        private string connectionString;


        //   private string connectionString = @"Data Source=E:\College\Semester 4\PRG455\Final Project\AirlineReservation\AirlineReservation\bin\Debug\AirlineReservation.db;Version=3;";






        private frmSearch _searchForm;


        public frmPurchase(int selectedFlightID, frmSearch searchForm) 
        {
            InitializeComponent();
            this.flightID = selectedFlightID;
            this.Load += new EventHandler(frmPurchase_Load);
            this.cmbTicketQuantity.SelectedIndexChanged += new EventHandler(cmbTicketQuantity_SelectedIndexChanged);

            this.rdoFirstClass.CheckedChanged += new EventHandler(rdoFirstClass_CheckedChanged);
            this.rdoCoach.CheckedChanged += new EventHandler(rdoCoach_CheckedChanged);

            this._searchForm = searchForm;

            txtName.TextChanged += new EventHandler(TextFields_TextChanged);
            txtTelephone.TextChanged += new EventHandler(TextFields_TextChanged);
            txtAddress.TextChanged += new EventHandler(TextFields_TextChanged);
            btnPurchase.Enabled = false;

            // Dynamically set the database path using System.IO.Path.Combine

            connectionString = $"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AirlineReservation.db")}; Version=3;";


            conn = new SQLiteConnection(connectionString);
        }

        private void TextFields_TextChanged(object sender, EventArgs e)
        {
            // Check if all required fields are filled
            btnPurchase.Enabled = !string.IsNullOrWhiteSpace(txtName.Text) &&
                                  !string.IsNullOrWhiteSpace(txtTelephone.Text) &&
                                  !string.IsNullOrWhiteSpace(txtAddress.Text);
        }

        private void cmbTicketQuantity_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTotalPriceDisplay(); 
        }

        private void UpdateTotalPriceDisplay()
        {
            int ticketQuantity = 1;

            if (cmbTicketQuantity.SelectedIndex < 0 || (!rdoFirstClass.Checked && !rdoCoach.Checked))
            {
                lblTotalPrice.Text = "Select class and quantity"; 
                return;
            }

            if (cmbTicketQuantity.SelectedItem != null)
            {
                int.TryParse(cmbTicketQuantity.SelectedItem.ToString(), out ticketQuantity);
            }

            decimal selectedPrice = rdoFirstClass.Checked
                ? decimal.Parse(lblPriceFirstClass.Text.Substring(lblPriceFirstClass.Text.IndexOf("$") + 1))
                : decimal.Parse(lblPriceCoach.Text.Substring(lblPriceCoach.Text.IndexOf("$") + 1));

            decimal totalPrice = selectedPrice * ticketQuantity;
            lblTotalPrice.Text = $"Total: ${totalPrice}";
        }

        private void rdoFirstClass_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoFirstClass.Checked)
            {
                lblPriceFirstClass.Visible = true;
                lblPriceCoach.Visible = true;
            }

            UpdateTotalPriceDisplay();
        }

        private void rdoCoach_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoCoach.Checked)
            {
                lblPriceFirstClass.Visible = true;
                lblPriceCoach.Visible = true;
            }

            UpdateTotalPriceDisplay();
        }

        private void frmPurchase_Load(object sender, EventArgs e)
        {
            LoadFlightDetails();

            cmbTicketQuantity.Items.Clear();




            for (int i = 1; i <= 10; i++)
            {
                cmbTicketQuantity.Items.Add(i.ToString());
            }

            cmbTicketQuantity.SelectedIndex = 0; 
        }

        private void LoadFlightDetails()
        {
            string query = "SELECT * FROM FlightRecords WHERE FlightID = @FlightID";
            conn.Open();
            using (var cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FlightID", flightID);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblFlightID.Text = reader["FlightID"].ToString();
                        lblDepartureCity.Text = reader["DepartureCity"].ToString();
                        lblDestinationCity.Text = reader["DestinationCity"].ToString();
                        lblDepartureDate.Text = Convert.ToDateTime(reader["DepartureDate"]).ToShortDateString() + " " + reader["DepartureTime"].ToString();
                        lblArrivalDateTime.Text = Convert.ToDateTime(reader["ArrivalDate"]).ToShortDateString() + " " + reader["ArrivalTime"].ToString();
                        lblPriceFirstClass.Text = $"First Class: ${reader["PriceFirstClass"].ToString()}";
                        lblPriceCoach.Text = $"Coach: ${reader["PriceCoach"].ToString()}";

                        lblTotalPrice.Text = rdoFirstClass.Checked ? lblPriceFirstClass.Text : lblPriceCoach.Text;
                    }
                }
            }
            conn.Close();
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(cmbTicketQuantity.SelectedItem.ToString(), out int ticketQuantity))
            {
                MessageBox.Show("Invalid ticket quantity selected.");
                return;
            }



            decimal basePrice = rdoFirstClass.Checked
                ? decimal.Parse(lblPriceFirstClass.Text.Substring(lblPriceFirstClass.Text.IndexOf("$") + 1))
                : decimal.Parse(lblPriceCoach.Text.Substring(lblPriceCoach.Text.IndexOf("$") + 1));

            decimal taxRate = 0.13m; // tax rate of 13%
            decimal totalPrice = basePrice * ticketQuantity;
            decimal taxAmount = totalPrice * taxRate;
            decimal totalCost = totalPrice + taxAmount;

            int customerID = InsertCustomerAndGetID(txtName.Text, txtTelephone.Text, txtAddress.Text);
            if (customerID == -1)
            {
                MessageBox.Show("Error inserting customer details.");
                return;
            }

            SQLiteTransaction transaction = null; 
            try
            {
                conn.Open();
                transaction = conn.BeginTransaction(); 

                using (var cmd = new SQLiteCommand(conn))
                {
                    cmd.Transaction = transaction;
                
                    cmd.CommandText = @"INSERT INTO FlightPurchases (CustomerID, FlightID, Class, Price, Tax, TotalCost) 
                                VALUES (@CustomerID, @FlightID, @Class, @Price, @Tax, @TotalCost)";
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    cmd.Parameters.AddWithValue("@FlightID", flightID);
                    cmd.Parameters.AddWithValue("@Class", rdoFirstClass.Checked ? "First Class" : "Coach");
                    cmd.Parameters.AddWithValue("@Price", basePrice);
                    cmd.Parameters.AddWithValue("@Tax", taxAmount);
                    cmd.Parameters.AddWithValue("@TotalCost", totalCost);
                    cmd.ExecuteNonQuery();

                    // Update FlightRecords table
                    string updateQuery = rdoFirstClass.Checked
                        ? @"UPDATE FlightRecords SET SeatsAvailableFirstClass = SeatsAvailableFirstClass - @Qty, 
                    SeatsSoldFirstClass = SeatsSoldFirstClass + @Qty WHERE FlightID = @FlightID"
                        : @"UPDATE FlightRecords SET SeatsAvailableCoach = SeatsAvailableCoach - @Qty, 
                    SeatsSoldCoach = SeatsSoldCoach + @Qty WHERE FlightID = @FlightID";
                    cmd.CommandText = updateQuery;
                    cmd.Parameters.Clear(); 
                    cmd.Parameters.AddWithValue("@Qty", ticketQuantity);
                    cmd.Parameters.AddWithValue("@FlightID", flightID);
                    cmd.ExecuteNonQuery();

               
                    transaction.Commit();

                    MessageBox.Show($"Booking successful!");

                    this.Hide();

                    // Show receipt form
                    frmReceipt receiptForm = new frmReceipt(flightID.ToString(), lblDepartureCity.Text, lblDestinationCity.Text,
                        lblDepartureDate.Text, lblArrivalDateTime.Text, ticketQuantity, txtName.Text, txtTelephone.Text,
                        txtAddress.Text, totalPrice, totalCost, rdoFirstClass.Checked ? "First Class" : "Coach");
                    receiptForm.ShowDialog();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                transaction?.Rollback();
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }

        }



        private int InsertCustomerAndGetID(string name, string telephone, string address)
        {
            string insertCustomerQuery = @"INSERT INTO CustomerInformation (Name, Telephone, Address) VALUES (@Name, @Telephone, @Address);
                                   SELECT last_insert_rowid();"; 

            try
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(insertCustomerQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Telephone", telephone);
                    cmd.Parameters.AddWithValue("@Address", address);

                    var result = cmd.ExecuteScalar();
                    return Convert.ToInt32(result); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inserting customer: {ex.Message}");
                return -1; 
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }


        private void btnBack_Click(object sender, EventArgs e)

        {
            this.Close(); 
        }


    }
}

