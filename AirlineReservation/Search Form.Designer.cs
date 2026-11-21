
namespace AirlineReservation
{
    partial class frmSearch
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dtpDepartureDate = new System.Windows.Forms.DateTimePicker();
            this.lblDepartureCity = new System.Windows.Forms.Label();
            this.lblDestinationCity = new System.Windows.Forms.Label();
            this.lblDepartureDate = new System.Windows.Forms.Label();
            this.dgvFlights = new System.Windows.Forms.DataGridView();
            this.btnSearch = new System.Windows.Forms.Button();
            this.cmbDepartureCity = new System.Windows.Forms.ComboBox();
            this.cmbDestinationCity = new System.Windows.Forms.ComboBox();
            this.btnBookFlight = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpDepartureDate
            // 
            this.dtpDepartureDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDepartureDate.Location = new System.Drawing.Point(174, 123);
            this.dtpDepartureDate.Name = "dtpDepartureDate";
            this.dtpDepartureDate.Size = new System.Drawing.Size(225, 24);
            this.dtpDepartureDate.TabIndex = 2;
            // 
            // lblDepartureCity
            // 
            this.lblDepartureCity.AutoSize = true;
            this.lblDepartureCity.BackColor = System.Drawing.Color.Transparent;
            this.lblDepartureCity.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartureCity.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblDepartureCity.Location = new System.Drawing.Point(12, 24);
            this.lblDepartureCity.Name = "lblDepartureCity";
            this.lblDepartureCity.Size = new System.Drawing.Size(139, 24);
            this.lblDepartureCity.TabIndex = 3;
            this.lblDepartureCity.Text = "Departure City:";
            // 
            // lblDestinationCity
            // 
            this.lblDestinationCity.AutoSize = true;
            this.lblDestinationCity.BackColor = System.Drawing.Color.Transparent;
            this.lblDestinationCity.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestinationCity.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblDestinationCity.Location = new System.Drawing.Point(12, 66);
            this.lblDestinationCity.Name = "lblDestinationCity";
            this.lblDestinationCity.Size = new System.Drawing.Size(151, 24);
            this.lblDestinationCity.TabIndex = 4;
            this.lblDestinationCity.Text = "Destination City:";
            // 
            // lblDepartureDate
            // 
            this.lblDepartureDate.AutoSize = true;
            this.lblDepartureDate.BackColor = System.Drawing.Color.Transparent;
            this.lblDepartureDate.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartureDate.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblDepartureDate.Location = new System.Drawing.Point(12, 124);
            this.lblDepartureDate.Name = "lblDepartureDate";
            this.lblDepartureDate.Size = new System.Drawing.Size(147, 24);
            this.lblDepartureDate.TabIndex = 5;
            this.lblDepartureDate.Text = "Departure Date:";
            // 
            // dgvFlights
            // 
            this.dgvFlights.AllowUserToAddRows = false;
            this.dgvFlights.AllowUserToDeleteRows = false;
            this.dgvFlights.AllowUserToResizeColumns = false;
            this.dgvFlights.AllowUserToResizeRows = false;
            this.dgvFlights.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFlights.Location = new System.Drawing.Point(16, 179);
            this.dgvFlights.Name = "dgvFlights";
            this.dgvFlights.ReadOnly = true;
            this.dgvFlights.RowHeadersWidth = 51;
            this.dgvFlights.RowTemplate.Height = 24;
            this.dgvFlights.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFlights.Size = new System.Drawing.Size(761, 235);
            this.dgvFlights.TabIndex = 6;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnSearch.Location = new System.Drawing.Point(680, 111);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(97, 52);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // cmbDepartureCity
            // 
            this.cmbDepartureCity.BackColor = System.Drawing.SystemColors.Window;
            this.cmbDepartureCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDepartureCity.FormattingEnabled = true;
            this.cmbDepartureCity.Location = new System.Drawing.Point(174, 25);
            this.cmbDepartureCity.Name = "cmbDepartureCity";
            this.cmbDepartureCity.Size = new System.Drawing.Size(225, 26);
            this.cmbDepartureCity.TabIndex = 8;
            // 
            // cmbDestinationCity
            // 
            this.cmbDestinationCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDestinationCity.FormattingEnabled = true;
            this.cmbDestinationCity.Location = new System.Drawing.Point(174, 67);
            this.cmbDestinationCity.Name = "cmbDestinationCity";
            this.cmbDestinationCity.Size = new System.Drawing.Size(225, 26);
            this.cmbDestinationCity.TabIndex = 9;
            // 
            // btnBookFlight
            // 
            this.btnBookFlight.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnBookFlight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBookFlight.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnBookFlight.Location = new System.Drawing.Point(680, 420);
            this.btnBookFlight.Name = "btnBookFlight";
            this.btnBookFlight.Size = new System.Drawing.Size(97, 51);
            this.btnBookFlight.TabIndex = 10;
            this.btnBookFlight.Text = "Book";
            this.btnBookFlight.UseVisualStyleBackColor = false;
            this.btnBookFlight.Click += new System.EventHandler(this.btnBookFlight_Click);
            // 
            // frmSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.BackgroundImage = global::AirlineReservation.Properties.Resources._121213;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(805, 483);
            this.Controls.Add(this.btnBookFlight);
            this.Controls.Add(this.cmbDestinationCity);
            this.Controls.Add(this.cmbDepartureCity);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.dgvFlights);
            this.Controls.Add(this.lblDepartureDate);
            this.Controls.Add(this.lblDestinationCity);
            this.Controls.Add(this.lblDepartureCity);
            this.Controls.Add(this.dtpDepartureDate);
            this.Name = "frmSearch";
            this.Text = "Flight Search";
            this.Load += new System.EventHandler(this.frmSearch_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DateTimePicker dtpDepartureDate;
        private System.Windows.Forms.Label lblDepartureCity;
        private System.Windows.Forms.Label lblDestinationCity;
        private System.Windows.Forms.Label lblDepartureDate;
        private System.Windows.Forms.DataGridView dgvFlights;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ComboBox cmbDepartureCity;
        private System.Windows.Forms.ComboBox cmbDestinationCity;
        private System.Windows.Forms.Button btnBookFlight;
    }
}

