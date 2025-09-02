namespace PetShopPaw
{
    partial class InitialForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.AppPanel = new System.Windows.Forms.Panel();
            this.AppLogoPanel = new System.Windows.Forms.Panel();
            this.AppNameLabelPanel = new System.Windows.Forms.Panel();
            this.AppNameLabel = new System.Windows.Forms.Label();
            this.AppLogo = new System.Windows.Forms.PictureBox();
            this.AppPanel.SuspendLayout();
            this.AppLogoPanel.SuspendLayout();
            this.AppNameLabelPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AppLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // AppPanel
            // 
            this.AppPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.AppPanel.Controls.Add(this.AppNameLabelPanel);
            this.AppPanel.Controls.Add(this.AppLogoPanel);
            this.AppPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AppPanel.Location = new System.Drawing.Point(0, 0);
            this.AppPanel.Margin = new System.Windows.Forms.Padding(0);
            this.AppPanel.Name = "AppPanel";
            this.AppPanel.Padding = new System.Windows.Forms.Padding(60);
            this.AppPanel.Size = new System.Drawing.Size(480, 600);
            this.AppPanel.TabIndex = 0;
            // 
            // AppLogoPanel
            // 
            this.AppLogoPanel.Controls.Add(this.AppLogo);
            this.AppLogoPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.AppLogoPanel.Location = new System.Drawing.Point(60, 60);
            this.AppLogoPanel.Name = "AppLogoPanel";
            this.AppLogoPanel.Size = new System.Drawing.Size(358, 358);
            this.AppLogoPanel.TabIndex = 0;
            // 
            // AppNameLabelPanel
            // 
            this.AppNameLabelPanel.Controls.Add(this.AppNameLabel);
            this.AppNameLabelPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AppNameLabelPanel.Location = new System.Drawing.Point(60, 418);
            this.AppNameLabelPanel.Name = "AppNameLabelPanel";
            this.AppNameLabelPanel.Size = new System.Drawing.Size(358, 120);
            this.AppNameLabelPanel.TabIndex = 1;
            // 
            // AppNameLabel
            // 
            this.AppNameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AppNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AppNameLabel.Location = new System.Drawing.Point(0, 0);
            this.AppNameLabel.Name = "AppNameLabel";
            this.AppNameLabel.Size = new System.Drawing.Size(358, 120);
            this.AppNameLabel.TabIndex = 0;
            this.AppNameLabel.Text = "PET SHOP\r\nPAW";
            this.AppNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AppLogo
            // 
            this.AppLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AppLogo.Image = global::PetShopPaw.Properties.Resources.cat_paw_icon_1730362_512;
            this.AppLogo.Location = new System.Drawing.Point(0, 0);
            this.AppLogo.Name = "AppLogo";
            this.AppLogo.Size = new System.Drawing.Size(358, 358);
            this.AppLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.AppLogo.TabIndex = 0;
            this.AppLogo.TabStop = false;
            // 
            // InitialForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(480, 600);
            this.Controls.Add(this.AppPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "InitialForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InitialForm";
            this.Load += new System.EventHandler(this.InitialForm_Load);
            this.AppPanel.ResumeLayout(false);
            this.AppLogoPanel.ResumeLayout(false);
            this.AppNameLabelPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AppLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel AppPanel;
        private System.Windows.Forms.Panel AppNameLabelPanel;
        private System.Windows.Forms.Label AppNameLabel;
        private System.Windows.Forms.Panel AppLogoPanel;
        private System.Windows.Forms.PictureBox AppLogo;
    }
}