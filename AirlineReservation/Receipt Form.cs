using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirlineReservation
{
    public partial class frmReceipt : Form
    {
        public frmReceipt(string flightID, string departureCity, string destinationCity, string departureDateTime, string arrivalDateTime, int numberOfTickets, string name, string telephone, string address, decimal totalPrice, decimal totalPaymentIncTax, string classType)

        {
            InitializeComponent();
            lblFlightID.Text = flightID;
            lblDepartureCity.Text = departureCity;
            lblDestinationCity.Text = destinationCity;
            lblDepartureDateTime.Text = departureDateTime;
            lblArrivalDateTime.Text = arrivalDateTime;
            lblNumberOfTicket.Text = numberOfTickets.ToString();
            lblName.Text = name;
            lblTelephone.Text = telephone;
            lblAddress.Text = address;
            lblTotalPrice.Text = totalPrice.ToString("C"); 
            lblTotalPaymentIncTax.Text = totalPaymentIncTax.ToString("C");
            lblClass.Text = classType; 

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
