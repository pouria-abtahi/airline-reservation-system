
namespace AirlineReservation
{
    partial class frmPurchase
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
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.btnPurchase = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.rdoFirstClass = new System.Windows.Forms.RadioButton();
            this.rdoCoach = new System.Windows.Forms.RadioButton();
            this.txtTelephone = new System.Windows.Forms.TextBox();
            this.lblFlightID = new System.Windows.Forms.Label();
            this.lblDepartureCity = new System.Windows.Forms.Label();
            this.lblDestinationCity = new System.Windows.Forms.Label();
            this.lblDepartureDate = new System.Windows.Forms.Label();
            this.lblArrivalDateTime = new System.Windows.Forms.Label();
            this.lblPriceFirstClass = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblPriceCoach = new System.Windows.Forms.Label();
            this.lblNumberOfTicket = new System.Windows.Forms.Label();
            this.cmbTicketQuantity = new System.Windows.Forms.ComboBox();
            this.grpPriceDetail = new System.Windows.Forms.GroupBox();
            this.grpFlightDetails = new System.Windows.Forms.GroupBox();
            this.grpPriceDetail.SuspendLayout();
            this.grpFlightDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(149, 307);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(240, 22);
            this.txtName.TabIndex = 0;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(149, 398);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(240, 119);
            this.txtAddress.TabIndex = 2;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblName.Location = new System.Drawing.Point(7, 310);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(136, 17);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Passenger Name:";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblAddress.Location = new System.Drawing.Point(71, 401);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(72, 17);
            this.lblAddress.TabIndex = 5;
            this.lblAddress.Text = "Address:";
            // 
            // lblTelephone
            // 
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.BackColor = System.Drawing.Color.Transparent;
            this.lblTelephone.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelephone.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblTelephone.Location = new System.Drawing.Point(53, 353);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(90, 17);
            this.lblTelephone.TabIndex = 6;
            this.lblTelephone.Text = "Telephone:";
            // 
            // btnPurchase
            // 
            this.btnPurchase.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnPurchase.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPurchase.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnPurchase.Location = new System.Drawing.Point(706, 468);
            this.btnPurchase.Name = "btnPurchase";
            this.btnPurchase.Size = new System.Drawing.Size(112, 61);
            this.btnPurchase.TabIndex = 7;
            this.btnPurchase.Text = "Purchase";
            this.btnPurchase.UseVisualStyleBackColor = false;
            this.btnPurchase.Click += new System.EventHandler(this.btnPurchase_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnBack.Location = new System.Drawing.Point(473, 468);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(114, 61);
            this.btnBack.TabIndex = 8;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // rdoFirstClass
            // 
            this.rdoFirstClass.AutoSize = true;
            this.rdoFirstClass.Location = new System.Drawing.Point(18, 98);
            this.rdoFirstClass.Name = "rdoFirstClass";
            this.rdoFirstClass.Size = new System.Drawing.Size(17, 16);
            this.rdoFirstClass.TabIndex = 9;
            this.rdoFirstClass.TabStop = true;
            this.rdoFirstClass.UseVisualStyleBackColor = true;
            // 
            // rdoCoach
            // 
            this.rdoCoach.AutoSize = true;
            this.rdoCoach.Location = new System.Drawing.Point(18, 40);
            this.rdoCoach.Name = "rdoCoach";
            this.rdoCoach.Size = new System.Drawing.Size(17, 16);
            this.rdoCoach.TabIndex = 10;
            this.rdoCoach.TabStop = true;
            this.rdoCoach.UseVisualStyleBackColor = true;
            // 
            // txtTelephone
            // 
            this.txtTelephone.Location = new System.Drawing.Point(149, 353);
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new System.Drawing.Size(240, 22);
            this.txtTelephone.TabIndex = 13;
            // 
            // lblFlightID
            // 
            this.lblFlightID.AutoSize = true;
            this.lblFlightID.ForeColor = System.Drawing.Color.LightCoral;
            this.lblFlightID.Location = new System.Drawing.Point(179, 34);
            this.lblFlightID.Name = "lblFlightID";
            this.lblFlightID.Size = new System.Drawing.Size(52, 17);
            this.lblFlightID.TabIndex = 14;
            this.lblFlightID.Text = "label1";
            // 
            // lblDepartureCity
            // 
            this.lblDepartureCity.AutoSize = true;
            this.lblDepartureCity.ForeColor = System.Drawing.Color.LightCoral;
            this.lblDepartureCity.Location = new System.Drawing.Point(179, 74);
            this.lblDepartureCity.Name = "lblDepartureCity";
            this.lblDepartureCity.Size = new System.Drawing.Size(52, 17);
            this.lblDepartureCity.TabIndex = 15;
            this.lblDepartureCity.Text = "label2";
            // 
            // lblDestinationCity
            // 
            this.lblDestinationCity.AutoSize = true;
            this.lblDestinationCity.ForeColor = System.Drawing.Color.LightCoral;
            this.lblDestinationCity.Location = new System.Drawing.Point(179, 109);
            this.lblDestinationCity.Name = "lblDestinationCity";
            this.lblDestinationCity.Size = new System.Drawing.Size(52, 17);
            this.lblDestinationCity.TabIndex = 16;
            this.lblDestinationCity.Text = "label3";
            // 
            // lblDepartureDate
            // 
            this.lblDepartureDate.AutoSize = true;
            this.lblDepartureDate.ForeColor = System.Drawing.Color.LightCoral;
            this.lblDepartureDate.Location = new System.Drawing.Point(179, 151);
            this.lblDepartureDate.Name = "lblDepartureDate";
            this.lblDepartureDate.Size = new System.Drawing.Size(52, 17);
            this.lblDepartureDate.TabIndex = 17;
            this.lblDepartureDate.Text = "label4";
            // 
            // lblArrivalDateTime
            // 
            this.lblArrivalDateTime.AutoSize = true;
            this.lblArrivalDateTime.ForeColor = System.Drawing.Color.LightCoral;
            this.lblArrivalDateTime.Location = new System.Drawing.Point(179, 194);
            this.lblArrivalDateTime.Name = "lblArrivalDateTime";
            this.lblArrivalDateTime.Size = new System.Drawing.Size(52, 17);
            this.lblArrivalDateTime.TabIndex = 18;
            this.lblArrivalDateTime.Text = "label5";
            // 
            // lblPriceFirstClass
            // 
            this.lblPriceFirstClass.AutoSize = true;
            this.lblPriceFirstClass.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceFirstClass.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblPriceFirstClass.Location = new System.Drawing.Point(41, 92);
            this.lblPriceFirstClass.Name = "lblPriceFirstClass";
            this.lblPriceFirstClass.Size = new System.Drawing.Size(61, 24);
            this.lblPriceFirstClass.TabIndex = 19;
            this.lblPriceFirstClass.Text = "label6";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.label1.Location = new System.Drawing.Point(23, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 17);
            this.label1.TabIndex = 20;
            this.label1.Text = "Flight ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.label2.Location = new System.Drawing.Point(8, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 17);
            this.label2.TabIndex = 21;
            this.label2.Text = "DepartureCity:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.label3.Location = new System.Drawing.Point(8, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 17);
            this.label3.TabIndex = 22;
            this.label3.Text = "Destination City:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.label4.Location = new System.Drawing.Point(8, 151);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(165, 17);
            this.label4.TabIndex = 23;
            this.label4.Text = "Departure Date/Time:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.label5.Location = new System.Drawing.Point(8, 194);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(139, 17);
            this.label5.TabIndex = 24;
            this.label5.Text = "Arrival Date/Time:";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblTotalPrice.Location = new System.Drawing.Point(41, 194);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(61, 23);
            this.lblTotalPrice.TabIndex = 25;
            this.lblTotalPrice.Text = "Price:";
            // 
            // lblPriceCoach
            // 
            this.lblPriceCoach.AutoSize = true;
            this.lblPriceCoach.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceCoach.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblPriceCoach.Location = new System.Drawing.Point(41, 34);
            this.lblPriceCoach.Name = "lblPriceCoach";
            this.lblPriceCoach.Size = new System.Drawing.Size(61, 24);
            this.lblPriceCoach.TabIndex = 26;
            this.lblPriceCoach.Text = "label7";
            // 
            // lblNumberOfTicket
            // 
            this.lblNumberOfTicket.AutoSize = true;
            this.lblNumberOfTicket.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberOfTicket.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblNumberOfTicket.Location = new System.Drawing.Point(14, 145);
            this.lblNumberOfTicket.Name = "lblNumberOfTicket";
            this.lblNumberOfTicket.Size = new System.Drawing.Size(154, 23);
            this.lblNumberOfTicket.TabIndex = 27;
            this.lblNumberOfTicket.Text = "Number of Tickets";
            // 
            // cmbTicketQuantity
            // 
            this.cmbTicketQuantity.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTicketQuantity.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cmbTicketQuantity.FormattingEnabled = true;
            this.cmbTicketQuantity.Location = new System.Drawing.Point(183, 144);
            this.cmbTicketQuantity.Name = "cmbTicketQuantity";
            this.cmbTicketQuantity.Size = new System.Drawing.Size(121, 30);
            this.cmbTicketQuantity.TabIndex = 29;
            // 
            // grpPriceDetail
            // 
            this.grpPriceDetail.BackColor = System.Drawing.Color.Transparent;
            this.grpPriceDetail.Controls.Add(this.lblTotalPrice);
            this.grpPriceDetail.Controls.Add(this.cmbTicketQuantity);
            this.grpPriceDetail.Controls.Add(this.rdoFirstClass);
            this.grpPriceDetail.Controls.Add(this.lblNumberOfTicket);
            this.grpPriceDetail.Controls.Add(this.rdoCoach);
            this.grpPriceDetail.Controls.Add(this.lblPriceCoach);
            this.grpPriceDetail.Controls.Add(this.lblPriceFirstClass);
            this.grpPriceDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPriceDetail.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.grpPriceDetail.Location = new System.Drawing.Point(412, 12);
            this.grpPriceDetail.Name = "grpPriceDetail";
            this.grpPriceDetail.Size = new System.Drawing.Size(387, 232);
            this.grpPriceDetail.TabIndex = 30;
            this.grpPriceDetail.TabStop = false;
            this.grpPriceDetail.Text = "Price Detail";
            // 
            // grpFlightDetails
            // 
            this.grpFlightDetails.BackColor = System.Drawing.Color.Transparent;
            this.grpFlightDetails.Controls.Add(this.label1);
            this.grpFlightDetails.Controls.Add(this.lblFlightID);
            this.grpFlightDetails.Controls.Add(this.label5);
            this.grpFlightDetails.Controls.Add(this.lblDepartureCity);
            this.grpFlightDetails.Controls.Add(this.label4);
            this.grpFlightDetails.Controls.Add(this.lblDestinationCity);
            this.grpFlightDetails.Controls.Add(this.label3);
            this.grpFlightDetails.Controls.Add(this.lblDepartureDate);
            this.grpFlightDetails.Controls.Add(this.label2);
            this.grpFlightDetails.Controls.Add(this.lblArrivalDateTime);
            this.grpFlightDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFlightDetails.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.grpFlightDetails.Location = new System.Drawing.Point(22, 12);
            this.grpFlightDetails.Name = "grpFlightDetails";
            this.grpFlightDetails.Size = new System.Drawing.Size(347, 241);
            this.grpFlightDetails.TabIndex = 31;
            this.grpFlightDetails.TabStop = false;
            this.grpFlightDetails.Text = "Flight Detail";
            // 
            // frmPurchase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = global::AirlineReservation.Properties.Resources._121213;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(887, 539);
            this.Controls.Add(this.grpFlightDetails);
            this.Controls.Add(this.grpPriceDetail);
            this.Controls.Add(this.txtTelephone);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnPurchase);
            this.Controls.Add(this.lblTelephone);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.txtName);
            this.Name = "frmPurchase";
            this.Text = "Flight Purchase";
            this.Load += new System.EventHandler(this.frmPurchase_Load);
            this.grpPriceDetail.ResumeLayout(false);
            this.grpPriceDetail.PerformLayout();
            this.grpFlightDetails.ResumeLayout(false);
            this.grpFlightDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.Button btnPurchase;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.RadioButton rdoFirstClass;
        private System.Windows.Forms.RadioButton rdoCoach;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.Label lblFlightID;
        private System.Windows.Forms.Label lblDepartureCity;
        private System.Windows.Forms.Label lblDestinationCity;
        private System.Windows.Forms.Label lblDepartureDate;
        private System.Windows.Forms.Label lblArrivalDateTime;
        private System.Windows.Forms.Label lblPriceFirstClass;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Label lblPriceCoach;
        private System.Windows.Forms.Label lblNumberOfTicket;
        private System.Windows.Forms.ComboBox cmbTicketQuantity;
        private System.Windows.Forms.GroupBox grpPriceDetail;
        private System.Windows.Forms.GroupBox grpFlightDetails;
    }
}