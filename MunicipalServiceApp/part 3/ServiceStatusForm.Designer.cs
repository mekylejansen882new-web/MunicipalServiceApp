namespace MunicipalServiceApp
{
    partial class ServiceStatusForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtRequestID = new System.Windows.Forms.TextBox();
            this.btnTrack = new System.Windows.Forms.Button();
            this.lvRequests = new System.Windows.Forms.ListView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTitle.Location = new System.Drawing.Point(208, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(352, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Service Status Form";
            // 
            // txtRequestID
            // 
            this.txtRequestID.Location = new System.Drawing.Point(24, 64);
            this.txtRequestID.Multiline = true;
            this.txtRequestID.Name = "txtRequestID";
            this.txtRequestID.Size = new System.Drawing.Size(104, 26);
            this.txtRequestID.TabIndex = 1;
            this.txtRequestID.Text = "Search By ID";
            // 
            // btnTrack
            // 
            this.btnTrack.Location = new System.Drawing.Point(24, 119);
            this.btnTrack.Name = "btnTrack";
            this.btnTrack.Size = new System.Drawing.Size(132, 30);
            this.btnTrack.TabIndex = 2;
            this.btnTrack.Text = "Track Request";
            this.btnTrack.UseVisualStyleBackColor = true;
            this.btnTrack.Click += new System.EventHandler(this.btnTrack_Click);
            // 
            // lvRequests
            // 
            this.lvRequests.HideSelection = false;
            this.lvRequests.Location = new System.Drawing.Point(24, 176);
            this.lvRequests.Name = "lvRequests";
            this.lvRequests.Size = new System.Drawing.Size(121, 97);
            this.lvRequests.TabIndex = 3;
            this.lvRequests.UseCompatibleStateImageBehavior = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblStatus.Location = new System.Drawing.Point(12, 299);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(165, 28);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Display Requests";
            // 
            // ServiceStatusForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lvRequests);
            this.Controls.Add(this.btnTrack);
            this.Controls.Add(this.txtRequestID);
            this.Controls.Add(this.lblTitle);
            this.Name = "ServiceStatusForm";
            this.Text = "Service Status Form";
            this.Load += new System.EventHandler(this.ServiceStatusForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtRequestID;
        private System.Windows.Forms.Button btnTrack;
        private System.Windows.Forms.ListView lvRequests;
        private System.Windows.Forms.Label lblStatus;
    }
}