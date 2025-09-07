namespace PetShopPaw
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            this.RegisterButton = new System.Windows.Forms.Button();
            this.RegisterTextLabel = new System.Windows.Forms.Label();
            this.RegisterLogoPanel = new System.Windows.Forms.Panel();
            this.RegisterLogo = new System.Windows.Forms.PictureBox();
            this.AppPanel = new System.Windows.Forms.Panel();
            this.RegisterWrapperPanel = new System.Windows.Forms.Panel();
            this.PasswordConfirmTextBoxWrapperPanel = new System.Windows.Forms.Panel();
            this.PasswordConfirmTextBoxPanel = new System.Windows.Forms.Panel();
            this.PasswordConfirmTextBox = new System.Windows.Forms.TextBox();
            this.PasswordConfirmImagePanel = new System.Windows.Forms.Panel();
            this.PasswordConfirmImage = new System.Windows.Forms.PictureBox();
            this.RegisterTextBoxWrapperPanel = new System.Windows.Forms.Panel();
            this.RegisterTextBoxPanel = new System.Windows.Forms.Panel();
            this.LoginTextBox = new System.Windows.Forms.TextBox();
            this.RegisterImagePanel = new System.Windows.Forms.Panel();
            this.RegisterImage = new System.Windows.Forms.PictureBox();
            this.LoginButtonsPanel = new System.Windows.Forms.Panel();
            this.HasAccountLink = new System.Windows.Forms.LinkLabel();
            this.LoginLabelPanel = new System.Windows.Forms.Panel();
            this.RegisterLabel = new System.Windows.Forms.Label();
            this.PasswordTextBoxWrapperPanel = new System.Windows.Forms.Panel();
            this.PasswordTextBoxPanel = new System.Windows.Forms.Panel();
            this.PasswordTextBox = new System.Windows.Forms.TextBox();
            this.PasswordImagePanel = new System.Windows.Forms.Panel();
            this.PasswordImage = new System.Windows.Forms.PictureBox();
            this.RegisterLogoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.RegisterLogo)).BeginInit();
            this.AppPanel.SuspendLayout();
            this.RegisterWrapperPanel.SuspendLayout();
            this.PasswordConfirmTextBoxWrapperPanel.SuspendLayout();
            this.PasswordConfirmTextBoxPanel.SuspendLayout();
            this.PasswordConfirmImagePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PasswordConfirmImage)).BeginInit();
            this.RegisterTextBoxWrapperPanel.SuspendLayout();
            this.RegisterTextBoxPanel.SuspendLayout();
            this.RegisterImagePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.RegisterImage)).BeginInit();
            this.LoginButtonsPanel.SuspendLayout();
            this.LoginLabelPanel.SuspendLayout();
            this.PasswordTextBoxWrapperPanel.SuspendLayout();
            this.PasswordTextBoxPanel.SuspendLayout();
            this.PasswordImagePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PasswordImage)).BeginInit();
            this.SuspendLayout();
            // 
            // RegisterButton
            // 
            this.RegisterButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.RegisterButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.RegisterButton.Location = new System.Drawing.Point(0, 0);
            this.RegisterButton.Name = "RegisterButton";
            this.RegisterButton.Size = new System.Drawing.Size(422, 60);
            this.RegisterButton.TabIndex = 0;
            this.RegisterButton.Text = "Зареєструватися";
            this.RegisterButton.UseVisualStyleBackColor = true;
            this.RegisterButton.Click += new System.EventHandler(this.RegisterButton_Click);
            // 
            // RegisterTextLabel
            // 
            this.RegisterTextLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RegisterTextLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.RegisterTextLabel.Location = new System.Drawing.Point(120, 0);
            this.RegisterTextLabel.Name = "RegisterTextLabel";
            this.RegisterTextLabel.Size = new System.Drawing.Size(282, 100);
            this.RegisterTextLabel.TabIndex = 1;
            this.RegisterTextLabel.Text = "PET SHOP PAW";
            this.RegisterTextLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // RegisterLogoPanel
            // 
            this.RegisterLogoPanel.Controls.Add(this.RegisterTextLabel);
            this.RegisterLogoPanel.Controls.Add(this.RegisterLogo);
            this.RegisterLogoPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.RegisterLogoPanel.Location = new System.Drawing.Point(20, 20);
            this.RegisterLogoPanel.Name = "RegisterLogoPanel";
            this.RegisterLogoPanel.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.RegisterLogoPanel.Size = new System.Drawing.Size(422, 100);
            this.RegisterLogoPanel.TabIndex = 0;
            // 
            // RegisterLogo
            // 
            this.RegisterLogo.Dock = System.Windows.Forms.DockStyle.Left;
            this.RegisterLogo.Image = ((System.Drawing.Image)(resources.GetObject("RegisterLogo.Image")));
            this.RegisterLogo.Location = new System.Drawing.Point(20, 0);
            this.RegisterLogo.Name = "RegisterLogo";
            this.RegisterLogo.Size = new System.Drawing.Size(100, 100);
            this.RegisterLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.RegisterLogo.TabIndex = 0;
            this.RegisterLogo.TabStop = false;
            // 
            // AppPanel
            // 
            this.AppPanel.Controls.Add(this.RegisterWrapperPanel);
            this.AppPanel.Controls.Add(this.LoginButtonsPanel);
            this.AppPanel.Controls.Add(this.LoginLabelPanel);
            this.AppPanel.Controls.Add(this.RegisterLogoPanel);
            this.AppPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AppPanel.Location = new System.Drawing.Point(0, 0);
            this.AppPanel.Name = "AppPanel";
            this.AppPanel.Padding = new System.Windows.Forms.Padding(20);
            this.AppPanel.Size = new System.Drawing.Size(462, 553);
            this.AppPanel.TabIndex = 1;
            // 
            // RegisterWrapperPanel
            // 
            this.RegisterWrapperPanel.Controls.Add(this.PasswordTextBoxWrapperPanel);
            this.RegisterWrapperPanel.Controls.Add(this.PasswordConfirmTextBoxWrapperPanel);
            this.RegisterWrapperPanel.Controls.Add(this.RegisterTextBoxWrapperPanel);
            this.RegisterWrapperPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RegisterWrapperPanel.Location = new System.Drawing.Point(20, 190);
            this.RegisterWrapperPanel.Name = "RegisterWrapperPanel";
            this.RegisterWrapperPanel.Padding = new System.Windows.Forms.Padding(10);
            this.RegisterWrapperPanel.Size = new System.Drawing.Size(422, 243);
            this.RegisterWrapperPanel.TabIndex = 3;
            // 
            // PasswordConfirmTextBoxWrapperPanel
            // 
            this.PasswordConfirmTextBoxWrapperPanel.Controls.Add(this.PasswordConfirmTextBoxPanel);
            this.PasswordConfirmTextBoxWrapperPanel.Controls.Add(this.PasswordConfirmImagePanel);
            this.PasswordConfirmTextBoxWrapperPanel.Location = new System.Drawing.Point(13, 173);
            this.PasswordConfirmTextBoxWrapperPanel.Name = "PasswordConfirmTextBoxWrapperPanel";
            this.PasswordConfirmTextBoxWrapperPanel.Size = new System.Drawing.Size(396, 70);
            this.PasswordConfirmTextBoxWrapperPanel.TabIndex = 2;
            // 
            // PasswordConfirmTextBoxPanel
            // 
            this.PasswordConfirmTextBoxPanel.Controls.Add(this.PasswordConfirmTextBox);
            this.PasswordConfirmTextBoxPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PasswordConfirmTextBoxPanel.Location = new System.Drawing.Point(70, 0);
            this.PasswordConfirmTextBoxPanel.Name = "PasswordConfirmTextBoxPanel";
            this.PasswordConfirmTextBoxPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.PasswordConfirmTextBoxPanel.Size = new System.Drawing.Size(326, 70);
            this.PasswordConfirmTextBoxPanel.TabIndex = 1;
            // 
            // PasswordConfirmTextBox
            // 
            this.PasswordConfirmTextBox.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PasswordConfirmTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PasswordConfirmTextBox.Location = new System.Drawing.Point(0, 16);
            this.PasswordConfirmTextBox.MaxLength = 64;
            this.PasswordConfirmTextBox.Name = "PasswordConfirmTextBox";
            this.PasswordConfirmTextBox.Size = new System.Drawing.Size(326, 34);
            this.PasswordConfirmTextBox.TabIndex = 0;
            this.PasswordConfirmTextBox.UseSystemPasswordChar = true;
            this.PasswordConfirmTextBox.WordWrap = false;
            // 
            // PasswordConfirmImagePanel
            // 
            this.PasswordConfirmImagePanel.Controls.Add(this.PasswordConfirmImage);
            this.PasswordConfirmImagePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.PasswordConfirmImagePanel.Location = new System.Drawing.Point(0, 0);
            this.PasswordConfirmImagePanel.Name = "PasswordConfirmImagePanel";
            this.PasswordConfirmImagePanel.Padding = new System.Windows.Forms.Padding(0, 0, 20, 20);
            this.PasswordConfirmImagePanel.Size = new System.Drawing.Size(70, 70);
            this.PasswordConfirmImagePanel.TabIndex = 0;
            // 
            // PasswordConfirmImage
            // 
            this.PasswordConfirmImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PasswordConfirmImage.Image = global::PetShopPaw.Properties.Resources.password_icon_3064155;
            this.PasswordConfirmImage.Location = new System.Drawing.Point(0, 0);
            this.PasswordConfirmImage.Name = "PasswordConfirmImage";
            this.PasswordConfirmImage.Size = new System.Drawing.Size(50, 50);
            this.PasswordConfirmImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PasswordConfirmImage.TabIndex = 0;
            this.PasswordConfirmImage.TabStop = false;
            // 
            // RegisterTextBoxWrapperPanel
            // 
            this.RegisterTextBoxWrapperPanel.Controls.Add(this.RegisterTextBoxPanel);
            this.RegisterTextBoxWrapperPanel.Controls.Add(this.RegisterImagePanel);
            this.RegisterTextBoxWrapperPanel.Location = new System.Drawing.Point(13, 13);
            this.RegisterTextBoxWrapperPanel.Name = "RegisterTextBoxWrapperPanel";
            this.RegisterTextBoxWrapperPanel.Size = new System.Drawing.Size(396, 70);
            this.RegisterTextBoxWrapperPanel.TabIndex = 0;
            // 
            // RegisterTextBoxPanel
            // 
            this.RegisterTextBoxPanel.Controls.Add(this.LoginTextBox);
            this.RegisterTextBoxPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RegisterTextBoxPanel.Location = new System.Drawing.Point(70, 0);
            this.RegisterTextBoxPanel.Name = "RegisterTextBoxPanel";
            this.RegisterTextBoxPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.RegisterTextBoxPanel.Size = new System.Drawing.Size(326, 70);
            this.RegisterTextBoxPanel.TabIndex = 1;
            // 
            // LoginTextBox
            // 
            this.LoginTextBox.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LoginTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LoginTextBox.Location = new System.Drawing.Point(0, 16);
            this.LoginTextBox.MaxLength = 100;
            this.LoginTextBox.Name = "LoginTextBox";
            this.LoginTextBox.Size = new System.Drawing.Size(326, 34);
            this.LoginTextBox.TabIndex = 0;
            this.LoginTextBox.WordWrap = false;
            // 
            // RegisterImagePanel
            // 
            this.RegisterImagePanel.Controls.Add(this.RegisterImage);
            this.RegisterImagePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.RegisterImagePanel.Location = new System.Drawing.Point(0, 0);
            this.RegisterImagePanel.Name = "RegisterImagePanel";
            this.RegisterImagePanel.Padding = new System.Windows.Forms.Padding(0, 0, 20, 20);
            this.RegisterImagePanel.Size = new System.Drawing.Size(70, 70);
            this.RegisterImagePanel.TabIndex = 0;
            // 
            // RegisterImage
            // 
            this.RegisterImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RegisterImage.Image = global::PetShopPaw.Properties.Resources.login_icon_12123009;
            this.RegisterImage.Location = new System.Drawing.Point(0, 0);
            this.RegisterImage.Name = "RegisterImage";
            this.RegisterImage.Size = new System.Drawing.Size(50, 50);
            this.RegisterImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.RegisterImage.TabIndex = 0;
            this.RegisterImage.TabStop = false;
            // 
            // LoginButtonsPanel
            // 
            this.LoginButtonsPanel.Controls.Add(this.HasAccountLink);
            this.LoginButtonsPanel.Controls.Add(this.RegisterButton);
            this.LoginButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LoginButtonsPanel.Location = new System.Drawing.Point(20, 433);
            this.LoginButtonsPanel.Name = "LoginButtonsPanel";
            this.LoginButtonsPanel.Size = new System.Drawing.Size(422, 100);
            this.LoginButtonsPanel.TabIndex = 3;
            // 
            // HasAccountLink
            // 
            this.HasAccountLink.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HasAccountLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HasAccountLink.Location = new System.Drawing.Point(0, 60);
            this.HasAccountLink.Name = "HasAccountLink";
            this.HasAccountLink.Size = new System.Drawing.Size(422, 40);
            this.HasAccountLink.TabIndex = 1;
            this.HasAccountLink.TabStop = true;
            this.HasAccountLink.Text = "Вже є аккаунт";
            this.HasAccountLink.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.HasAccountLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.HasAccountLink_LinkClicked);
            // 
            // LoginLabelPanel
            // 
            this.LoginLabelPanel.Controls.Add(this.RegisterLabel);
            this.LoginLabelPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.LoginLabelPanel.Location = new System.Drawing.Point(20, 120);
            this.LoginLabelPanel.Name = "LoginLabelPanel";
            this.LoginLabelPanel.Size = new System.Drawing.Size(422, 70);
            this.LoginLabelPanel.TabIndex = 1;
            // 
            // RegisterLabel
            // 
            this.RegisterLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RegisterLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.RegisterLabel.Location = new System.Drawing.Point(0, 0);
            this.RegisterLabel.Name = "RegisterLabel";
            this.RegisterLabel.Size = new System.Drawing.Size(422, 70);
            this.RegisterLabel.TabIndex = 0;
            this.RegisterLabel.Text = "Реєстрація";
            this.RegisterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PasswordTextBoxWrapperPanel
            // 
            this.PasswordTextBoxWrapperPanel.Controls.Add(this.PasswordTextBoxPanel);
            this.PasswordTextBoxWrapperPanel.Controls.Add(this.PasswordImagePanel);
            this.PasswordTextBoxWrapperPanel.Location = new System.Drawing.Point(13, 104);
            this.PasswordTextBoxWrapperPanel.Name = "PasswordTextBoxWrapperPanel";
            this.PasswordTextBoxWrapperPanel.Size = new System.Drawing.Size(396, 70);
            this.PasswordTextBoxWrapperPanel.TabIndex = 1;
            // 
            // PasswordTextBoxPanel
            // 
            this.PasswordTextBoxPanel.Controls.Add(this.PasswordTextBox);
            this.PasswordTextBoxPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PasswordTextBoxPanel.Location = new System.Drawing.Point(70, 0);
            this.PasswordTextBoxPanel.Name = "PasswordTextBoxPanel";
            this.PasswordTextBoxPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.PasswordTextBoxPanel.Size = new System.Drawing.Size(326, 70);
            this.PasswordTextBoxPanel.TabIndex = 1;
            // 
            // PasswordTextBox
            // 
            this.PasswordTextBox.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PasswordTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PasswordTextBox.Location = new System.Drawing.Point(0, 16);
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
            this.PasswordImagePanel.Padding = new System.Windows.Forms.Padding(0, 0, 20, 20);
            this.PasswordImagePanel.Size = new System.Drawing.Size(70, 70);
            this.PasswordImagePanel.TabIndex = 0;
            // 
            // PasswordImage
            // 
            this.PasswordImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PasswordImage.Image = global::PetShopPaw.Properties.Resources.password_icon_3064155;
            this.PasswordImage.Location = new System.Drawing.Point(0, 0);
            this.PasswordImage.Name = "PasswordImage";
            this.PasswordImage.Size = new System.Drawing.Size(50, 50);
            this.PasswordImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PasswordImage.TabIndex = 0;
            this.PasswordImage.TabStop = false;
            // 
            // RegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(462, 553);
            this.Controls.Add(this.AppPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegisterForm";
            this.RegisterLogoPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.RegisterLogo)).EndInit();
            this.AppPanel.ResumeLayout(false);
            this.RegisterWrapperPanel.ResumeLayout(false);
            this.PasswordConfirmTextBoxWrapperPanel.ResumeLayout(false);
            this.PasswordConfirmTextBoxPanel.ResumeLayout(false);
            this.PasswordConfirmTextBoxPanel.PerformLayout();
            this.PasswordConfirmImagePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PasswordConfirmImage)).EndInit();
            this.RegisterTextBoxWrapperPanel.ResumeLayout(false);
            this.RegisterTextBoxPanel.ResumeLayout(false);
            this.RegisterTextBoxPanel.PerformLayout();
            this.RegisterImagePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.RegisterImage)).EndInit();
            this.LoginButtonsPanel.ResumeLayout(false);
            this.LoginLabelPanel.ResumeLayout(false);
            this.PasswordTextBoxWrapperPanel.ResumeLayout(false);
            this.PasswordTextBoxPanel.ResumeLayout(false);
            this.PasswordTextBoxPanel.PerformLayout();
            this.PasswordImagePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PasswordImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button RegisterButton;
        private System.Windows.Forms.Label RegisterTextLabel;
        private System.Windows.Forms.PictureBox RegisterLogo;
        private System.Windows.Forms.Panel RegisterLogoPanel;
        private System.Windows.Forms.Panel AppPanel;
        private System.Windows.Forms.Panel RegisterWrapperPanel;
        private System.Windows.Forms.Panel RegisterTextBoxWrapperPanel;
        private System.Windows.Forms.Panel RegisterTextBoxPanel;
        private System.Windows.Forms.TextBox LoginTextBox;
        private System.Windows.Forms.Panel RegisterImagePanel;
        private System.Windows.Forms.PictureBox RegisterImage;
        private System.Windows.Forms.Panel LoginButtonsPanel;
        private System.Windows.Forms.Panel LoginLabelPanel;
        private System.Windows.Forms.Label RegisterLabel;
        private System.Windows.Forms.Panel PasswordConfirmTextBoxWrapperPanel;
        private System.Windows.Forms.Panel PasswordConfirmTextBoxPanel;
        private System.Windows.Forms.TextBox PasswordConfirmTextBox;
        private System.Windows.Forms.Panel PasswordConfirmImagePanel;
        private System.Windows.Forms.PictureBox PasswordConfirmImage;
        private System.Windows.Forms.LinkLabel HasAccountLink;
        private System.Windows.Forms.Panel PasswordTextBoxWrapperPanel;
        private System.Windows.Forms.Panel PasswordTextBoxPanel;
        private System.Windows.Forms.TextBox PasswordTextBox;
        private System.Windows.Forms.Panel PasswordImagePanel;
        private System.Windows.Forms.PictureBox PasswordImage;
    }
}