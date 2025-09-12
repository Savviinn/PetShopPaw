namespace PetShopPaw
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.AppPanel = new System.Windows.Forms.Panel();
            this.LoginWrapperPanel = new System.Windows.Forms.Panel();
            this.PasswordTextBoxWrapperPanel = new System.Windows.Forms.Panel();
            this.PasswordTextBoxPanel = new System.Windows.Forms.Panel();
            this.PasswordTextBox = new System.Windows.Forms.TextBox();
            this.PasswordImagePanel = new System.Windows.Forms.Panel();
            this.PasswordImage = new System.Windows.Forms.PictureBox();
            this.LoginTextBoxWrapperPanel = new System.Windows.Forms.Panel();
            this.LoginTextBoxPanel = new System.Windows.Forms.Panel();
            this.LoginTextBox = new System.Windows.Forms.TextBox();
            this.LoginImagePanel = new System.Windows.Forms.Panel();
            this.LoginImage = new System.Windows.Forms.PictureBox();
            this.LoginButtonsPanel = new System.Windows.Forms.Panel();
            this.AccountNotExistsLink = new System.Windows.Forms.LinkLabel();
            this.LoginButton = new System.Windows.Forms.Button();
            this.LoginLabelPanel = new System.Windows.Forms.Panel();
            this.LoginLabel = new System.Windows.Forms.Label();
            this.LoginLogoPanel = new System.Windows.Forms.Panel();
            this.LogoTextLabel = new System.Windows.Forms.Label();
            this.LoginLogoImage = new System.Windows.Forms.PictureBox();
            this.AppPanel.SuspendLayout();
            this.LoginWrapperPanel.SuspendLayout();
            this.PasswordTextBoxWrapperPanel.SuspendLayout();
            this.PasswordTextBoxPanel.SuspendLayout();
            this.PasswordImagePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PasswordImage)).BeginInit();
            this.LoginTextBoxWrapperPanel.SuspendLayout();
            this.LoginTextBoxPanel.SuspendLayout();
            this.LoginImagePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LoginImage)).BeginInit();
            this.LoginButtonsPanel.SuspendLayout();
            this.LoginLabelPanel.SuspendLayout();
            this.LoginLogoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LoginLogoImage)).BeginInit();
            this.SuspendLayout();
            // 
            // AppPanel
            // 
            this.AppPanel.Controls.Add(this.LoginWrapperPanel);
            this.AppPanel.Controls.Add(this.LoginButtonsPanel);
            this.AppPanel.Controls.Add(this.LoginLabelPanel);
            this.AppPanel.Controls.Add(this.LoginLogoPanel);
            this.AppPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AppPanel.Location = new System.Drawing.Point(0, 0);
            this.AppPanel.Name = "AppPanel";
            this.AppPanel.Padding = new System.Windows.Forms.Padding(20);
            this.AppPanel.Size = new System.Drawing.Size(462, 553);
            this.AppPanel.TabIndex = 0;
            // 
            // LoginWrapperPanel
            // 
            this.LoginWrapperPanel.Controls.Add(this.PasswordTextBoxWrapperPanel);
            this.LoginWrapperPanel.Controls.Add(this.LoginTextBoxWrapperPanel);
            this.LoginWrapperPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoginWrapperPanel.Location = new System.Drawing.Point(20, 220);
            this.LoginWrapperPanel.Name = "LoginWrapperPanel";
            this.LoginWrapperPanel.Padding = new System.Windows.Forms.Padding(10);
            this.LoginWrapperPanel.Size = new System.Drawing.Size(422, 213);
            this.LoginWrapperPanel.TabIndex = 2;
            // 
            // PasswordTextBoxWrapperPanel
            // 
            this.PasswordTextBoxWrapperPanel.Controls.Add(this.PasswordTextBoxPanel);
            this.PasswordTextBoxWrapperPanel.Controls.Add(this.PasswordImagePanel);
            this.PasswordTextBoxWrapperPanel.Location = new System.Drawing.Point(13, 110);
            this.PasswordTextBoxWrapperPanel.Name = "PasswordTextBoxWrapperPanel";
            this.PasswordTextBoxWrapperPanel.Size = new System.Drawing.Size(396, 90);
            this.PasswordTextBoxWrapperPanel.TabIndex = 1;
            // 
            // PasswordTextBoxPanel
            // 
            this.PasswordTextBoxPanel.Controls.Add(this.PasswordTextBox);
            this.PasswordTextBoxPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PasswordTextBoxPanel.Location = new System.Drawing.Point(70, 0);
            this.PasswordTextBoxPanel.Name = "PasswordTextBoxPanel";
            this.PasswordTextBoxPanel.Padding = new System.Windows.Forms.Padding(0, 20, 0, 20);
            this.PasswordTextBoxPanel.Size = new System.Drawing.Size(326, 90);
            this.PasswordTextBoxPanel.TabIndex = 1;
            // 
            // PasswordTextBox
            // 
            this.PasswordTextBox.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PasswordTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PasswordTextBox.Location = new System.Drawing.Point(0, 36);
            this.PasswordTextBox.MaxLength = 64;
            this.PasswordTextBox.Name = "PasswordTextBox";
            this.PasswordTextBox.Size = new System.Drawing.Size(326, 34);
            this.PasswordTextBox.TabIndex = 0;
            this.PasswordTextBox.UseSystemPasswordChar = true;
            this.PasswordTextBox.WordWrap = false;
            // 
            // PasswordImagePanel
            // 
            this.PasswordImagePanel.Controls.Add(this.PasswordImage);
            this.PasswordImagePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.PasswordImagePanel.Location = new System.Drawing.Point(0, 0);
            this.PasswordImagePanel.Name = "PasswordImagePanel";
            this.PasswordImagePanel.Padding = new System.Windows.Forms.Padding(0, 20, 20, 20);
            this.PasswordImagePanel.Size = new System.Drawing.Size(70, 90);
            this.PasswordImagePanel.TabIndex = 0;
            // 
            // PasswordImage
            // 
            this.PasswordImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PasswordImage.Image = global::PetShopPaw.Properties.Resources.password_icon_3064155;
            this.PasswordImage.Location = new System.Drawing.Point(0, 20);
            this.PasswordImage.Name = "PasswordImage";
            this.PasswordImage.Size = new System.Drawing.Size(50, 50);
            this.PasswordImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PasswordImage.TabIndex = 0;
            this.PasswordImage.TabStop = false;
            // 
            // LoginTextBoxWrapperPanel
            // 
            this.LoginTextBoxWrapperPanel.Controls.Add(this.LoginTextBoxPanel);
            this.LoginTextBoxWrapperPanel.Controls.Add(this.LoginImagePanel);
            this.LoginTextBoxWrapperPanel.Location = new System.Drawing.Point(13, 13);
            this.LoginTextBoxWrapperPanel.Name = "LoginTextBoxWrapperPanel";
            this.LoginTextBoxWrapperPanel.Size = new System.Drawing.Size(396, 90);
            this.LoginTextBoxWrapperPanel.TabIndex = 0;
            // 
            // LoginTextBoxPanel
            // 
            this.LoginTextBoxPanel.Controls.Add(this.LoginTextBox);
            this.LoginTextBoxPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoginTextBoxPanel.Location = new System.Drawing.Point(70, 0);
            this.LoginTextBoxPanel.Name = "LoginTextBoxPanel";
            this.LoginTextBoxPanel.Padding = new System.Windows.Forms.Padding(0, 20, 0, 20);
            this.LoginTextBoxPanel.Size = new System.Drawing.Size(326, 90);
            this.LoginTextBoxPanel.TabIndex = 1;
            // 
            // LoginTextBox
            // 
            this.LoginTextBox.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LoginTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LoginTextBox.Location = new System.Drawing.Point(0, 36);
            this.LoginTextBox.MaxLength = 100;
            this.LoginTextBox.Name = "LoginTextBox";
            this.LoginTextBox.Size = new System.Drawing.Size(326, 34);
            this.LoginTextBox.TabIndex = 0;
            this.LoginTextBox.WordWrap = false;
            // 
            // LoginImagePanel
            // 
            this.LoginImagePanel.Controls.Add(this.LoginImage);
            this.LoginImagePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.LoginImagePanel.Location = new System.Drawing.Point(0, 0);
            this.LoginImagePanel.Name = "LoginImagePanel";
            this.LoginImagePanel.Padding = new System.Windows.Forms.Padding(0, 20, 20, 20);
            this.LoginImagePanel.Size = new System.Drawing.Size(70, 90);
            this.LoginImagePanel.TabIndex = 0;
            // 
            // LoginImage
            // 
            this.LoginImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoginImage.Image = global::PetShopPaw.Properties.Resources.login_icon_12123009;
            this.LoginImage.Location = new System.Drawing.Point(0, 20);
            this.LoginImage.Name = "LoginImage";
            this.LoginImage.Size = new System.Drawing.Size(50, 50);
            this.LoginImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LoginImage.TabIndex = 0;
            this.LoginImage.TabStop = false;
            // 
            // LoginButtonsPanel
            // 
            this.LoginButtonsPanel.Controls.Add(this.AccountNotExistsLink);
            this.LoginButtonsPanel.Controls.Add(this.LoginButton);
            this.LoginButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LoginButtonsPanel.Location = new System.Drawing.Point(20, 433);
            this.LoginButtonsPanel.Name = "LoginButtonsPanel";
            this.LoginButtonsPanel.Size = new System.Drawing.Size(422, 100);
            this.LoginButtonsPanel.TabIndex = 3;
            // 
            // AccountNotExistsLink
            // 
            this.AccountNotExistsLink.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AccountNotExistsLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AccountNotExistsLink.Location = new System.Drawing.Point(0, 60);
            this.AccountNotExistsLink.Name = "AccountNotExistsLink";
            this.AccountNotExistsLink.Size = new System.Drawing.Size(422, 40);
            this.AccountNotExistsLink.TabIndex = 1;
            this.AccountNotExistsLink.TabStop = true;
            this.AccountNotExistsLink.Text = "Немає аккаунту?";
            this.AccountNotExistsLink.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.AccountNotExistsLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.AccountNotExistsLink_LinkClicked);
            // 
            // LoginButton
            // 
            this.LoginButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.LoginButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LoginButton.Location = new System.Drawing.Point(0, 0);
            this.LoginButton.Name = "LoginButton";
            this.LoginButton.Size = new System.Drawing.Size(422, 60);
            this.LoginButton.TabIndex = 0;
            this.LoginButton.Text = "Увійти";
            this.LoginButton.UseVisualStyleBackColor = true;
            this.LoginButton.Click += new System.EventHandler(this.LoginButton_Click);
            // 
            // LoginLabelPanel
            // 
            this.LoginLabelPanel.Controls.Add(this.LoginLabel);
            this.LoginLabelPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.LoginLabelPanel.Location = new System.Drawing.Point(20, 120);
            this.LoginLabelPanel.Name = "LoginLabelPanel";
            this.LoginLabelPanel.Size = new System.Drawing.Size(422, 100);
            this.LoginLabelPanel.TabIndex = 1;
            // 
            // LoginLabel
            // 
            this.LoginLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoginLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LoginLabel.Location = new System.Drawing.Point(0, 0);
            this.LoginLabel.Name = "LoginLabel";
            this.LoginLabel.Size = new System.Drawing.Size(422, 100);
            this.LoginLabel.TabIndex = 0;
            this.LoginLabel.Text = "Авторизація";
            this.LoginLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoginLogoPanel
            // 
            this.LoginLogoPanel.Controls.Add(this.LogoTextLabel);
            this.LoginLogoPanel.Controls.Add(this.LoginLogoImage);
            this.LoginLogoPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.LoginLogoPanel.Location = new System.Drawing.Point(20, 20);
            this.LoginLogoPanel.Name = "LoginLogoPanel";
            this.LoginLogoPanel.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.LoginLogoPanel.Size = new System.Drawing.Size(422, 100);
            this.LoginLogoPanel.TabIndex = 0;
            // 
            // LogoTextLabel
            // 
            this.LogoTextLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogoTextLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LogoTextLabel.Location = new System.Drawing.Point(120, 0);
            this.LogoTextLabel.Name = "LogoTextLabel";
            this.LogoTextLabel.Size = new System.Drawing.Size(282, 100);
            this.LogoTextLabel.TabIndex = 1;
            this.LogoTextLabel.Text = "PET SHOP PAW";
            this.LogoTextLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoginLogoImage
            // 
            this.LoginLogoImage.Dock = System.Windows.Forms.DockStyle.Left;
            this.LoginLogoImage.Image = ((System.Drawing.Image)(resources.GetObject("LoginLogoImage.Image")));
            this.LoginLogoImage.Location = new System.Drawing.Point(20, 0);
            this.LoginLogoImage.Name = "LoginLogoImage";
            this.LoginLogoImage.Size = new System.Drawing.Size(100, 100);
            this.LoginLogoImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LoginLogoImage.TabIndex = 0;
            this.LoginLogoImage.TabStop = false;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(462, 553);
            this.Controls.Add(this.AppPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Авторизація";
            this.AppPanel.ResumeLayout(false);
            this.LoginWrapperPanel.ResumeLayout(false);
            this.PasswordTextBoxWrapperPanel.ResumeLayout(false);
            this.PasswordTextBoxPanel.ResumeLayout(false);
            this.PasswordTextBoxPanel.PerformLayout();
            this.PasswordImagePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PasswordImage)).EndInit();
            this.LoginTextBoxWrapperPanel.ResumeLayout(false);
            this.LoginTextBoxPanel.ResumeLayout(false);
            this.LoginTextBoxPanel.PerformLayout();
            this.LoginImagePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.LoginImage)).EndInit();
            this.LoginButtonsPanel.ResumeLayout(false);
            this.LoginLabelPanel.ResumeLayout(false);
            this.LoginLogoPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.LoginLogoImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel AppPanel;
        private System.Windows.Forms.Panel LoginWrapperPanel;
        private System.Windows.Forms.Panel PasswordTextBoxWrapperPanel;
        private System.Windows.Forms.Panel LoginTextBoxWrapperPanel;
        private System.Windows.Forms.Panel LoginButtonsPanel;
        private System.Windows.Forms.Panel LoginLabelPanel;
        private System.Windows.Forms.Panel LoginLogoPanel;
        private System.Windows.Forms.Label LoginLabel;
        private System.Windows.Forms.Label LogoTextLabel;
        private System.Windows.Forms.PictureBox LoginLogoImage;
        private System.Windows.Forms.LinkLabel AccountNotExistsLink;
        private System.Windows.Forms.Button LoginButton;
        private System.Windows.Forms.Panel PasswordTextBoxPanel;
        private System.Windows.Forms.Panel PasswordImagePanel;
        private System.Windows.Forms.Panel LoginTextBoxPanel;
        private System.Windows.Forms.Panel LoginImagePanel;
        private System.Windows.Forms.PictureBox PasswordImage;
        private System.Windows.Forms.PictureBox LoginImage;
        private System.Windows.Forms.TextBox PasswordTextBox;
        private System.Windows.Forms.TextBox LoginTextBox;
    }
}