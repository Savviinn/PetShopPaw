namespace PetShopPaw
{
    partial class ViewProductForm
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
            this.MainPanel = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ProductSellerLabel = new System.Windows.Forms.Label();
            this.ProductStockLabel = new System.Windows.Forms.Label();
            this.ProductStockTextBox = new System.Windows.Forms.TextBox();
            this.ProductPriceTextBox = new System.Windows.Forms.TextBox();
            this.ProductPriceLabel = new System.Windows.Forms.Label();
            this.ProductDescriptionTextBox = new System.Windows.Forms.TextBox();
            this.ProductDescriptionLabel = new System.Windows.Forms.Label();
            this.ProductNameTextBox = new System.Windows.Forms.TextBox();
            this.ProductNameLabel = new System.Windows.Forms.Label();
            this.ButtonsPanel = new System.Windows.Forms.Panel();
            this.ConfirmPanel = new System.Windows.Forms.Panel();
            this.ReturnButton = new System.Windows.Forms.Button();
            this.AppPanel.SuspendLayout();
            this.MainPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.ButtonsPanel.SuspendLayout();
            this.ConfirmPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // AppPanel
            // 
            this.AppPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.AppPanel.Controls.Add(this.MainPanel);
            this.AppPanel.Controls.Add(this.ButtonsPanel);
            this.AppPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AppPanel.Location = new System.Drawing.Point(0, 0);
            this.AppPanel.Name = "AppPanel";
            this.AppPanel.Size = new System.Drawing.Size(800, 450);
            this.AppPanel.TabIndex = 2;
            // 
            // MainPanel
            // 
            this.MainPanel.Controls.Add(this.panel1);
            this.MainPanel.Controls.Add(this.ProductStockLabel);
            this.MainPanel.Controls.Add(this.ProductStockTextBox);
            this.MainPanel.Controls.Add(this.ProductPriceTextBox);
            this.MainPanel.Controls.Add(this.ProductPriceLabel);
            this.MainPanel.Controls.Add(this.ProductDescriptionTextBox);
            this.MainPanel.Controls.Add(this.ProductDescriptionLabel);
            this.MainPanel.Controls.Add(this.ProductNameTextBox);
            this.MainPanel.Controls.Add(this.ProductNameLabel);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MainPanel.Location = new System.Drawing.Point(0, 0);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Padding = new System.Windows.Forms.Padding(30);
            this.MainPanel.Size = new System.Drawing.Size(798, 342);
            this.MainPanel.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.ProductSellerLabel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(30, 30);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(738, 37);
            this.panel1.TabIndex = 8;
            // 
            // ProductSellerLabel
            // 
            this.ProductSellerLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProductSellerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProductSellerLabel.Location = new System.Drawing.Point(0, 0);
            this.ProductSellerLabel.Name = "ProductSellerLabel";
            this.ProductSellerLabel.Size = new System.Drawing.Size(738, 37);
            this.ProductSellerLabel.TabIndex = 0;
            this.ProductSellerLabel.Text = "Перегляд товару користувача";
            this.ProductSellerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProductStockLabel
            // 
            this.ProductStockLabel.AutoSize = true;
            this.ProductStockLabel.Location = new System.Drawing.Point(40, 280);
            this.ProductStockLabel.Margin = new System.Windows.Forms.Padding(10);
            this.ProductStockLabel.Name = "ProductStockLabel";
            this.ProductStockLabel.Size = new System.Drawing.Size(170, 20);
            this.ProductStockLabel.TabIndex = 7;
            this.ProductStockLabel.Text = "Товару в наявності";
            // 
            // ProductStockTextBox
            // 
            this.ProductStockTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.ProductStockTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ProductStockTextBox.Location = new System.Drawing.Point(230, 277);
            this.ProductStockTextBox.Margin = new System.Windows.Forms.Padding(10);
            this.ProductStockTextBox.Name = "ProductStockTextBox";
            this.ProductStockTextBox.ReadOnly = true;
            this.ProductStockTextBox.Size = new System.Drawing.Size(530, 27);
            this.ProductStockTextBox.TabIndex = 6;
            // 
            // ProductPriceTextBox
            // 
            this.ProductPriceTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.ProductPriceTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ProductPriceTextBox.Location = new System.Drawing.Point(230, 230);
            this.ProductPriceTextBox.Margin = new System.Windows.Forms.Padding(10);
            this.ProductPriceTextBox.Name = "ProductPriceTextBox";
            this.ProductPriceTextBox.ReadOnly = true;
            this.ProductPriceTextBox.Size = new System.Drawing.Size(530, 27);
            this.ProductPriceTextBox.TabIndex = 5;
            // 
            // ProductPriceLabel
            // 
            this.ProductPriceLabel.AutoSize = true;
            this.ProductPriceLabel.Location = new System.Drawing.Point(40, 233);
            this.ProductPriceLabel.Margin = new System.Windows.Forms.Padding(10);
            this.ProductPriceLabel.Name = "ProductPriceLabel";
            this.ProductPriceLabel.Size = new System.Drawing.Size(46, 20);
            this.ProductPriceLabel.TabIndex = 4;
            this.ProductPriceLabel.Text = "Ціна";
            // 
            // ProductDescriptionTextBox
            // 
            this.ProductDescriptionTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.ProductDescriptionTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ProductDescriptionTextBox.Location = new System.Drawing.Point(230, 120);
            this.ProductDescriptionTextBox.Multiline = true;
            this.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox";
            this.ProductDescriptionTextBox.ReadOnly = true;
            this.ProductDescriptionTextBox.Size = new System.Drawing.Size(530, 97);
            this.ProductDescriptionTextBox.TabIndex = 3;
            // 
            // ProductDescriptionLabel
            // 
            this.ProductDescriptionLabel.AutoSize = true;
            this.ProductDescriptionLabel.Location = new System.Drawing.Point(40, 123);
            this.ProductDescriptionLabel.Margin = new System.Windows.Forms.Padding(10);
            this.ProductDescriptionLabel.Name = "ProductDescriptionLabel";
            this.ProductDescriptionLabel.Size = new System.Drawing.Size(114, 20);
            this.ProductDescriptionLabel.TabIndex = 2;
            this.ProductDescriptionLabel.Text = "Опис товару";
            // 
            // ProductNameTextBox
            // 
            this.ProductNameTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.ProductNameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ProductNameTextBox.Location = new System.Drawing.Point(230, 80);
            this.ProductNameTextBox.Margin = new System.Windows.Forms.Padding(10);
            this.ProductNameTextBox.MaxLength = 100;
            this.ProductNameTextBox.Name = "ProductNameTextBox";
            this.ProductNameTextBox.ReadOnly = true;
            this.ProductNameTextBox.Size = new System.Drawing.Size(530, 27);
            this.ProductNameTextBox.TabIndex = 1;
            // 
            // ProductNameLabel
            // 
            this.ProductNameLabel.AutoSize = true;
            this.ProductNameLabel.Location = new System.Drawing.Point(40, 83);
            this.ProductNameLabel.Margin = new System.Windows.Forms.Padding(10);
            this.ProductNameLabel.Name = "ProductNameLabel";
            this.ProductNameLabel.Size = new System.Drawing.Size(124, 20);
            this.ProductNameLabel.TabIndex = 0;
            this.ProductNameLabel.Text = "Назва товару";
            // 
            // ButtonsPanel
            // 
            this.ButtonsPanel.Controls.Add(this.ConfirmPanel);
            this.ButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonsPanel.Location = new System.Drawing.Point(0, 342);
            this.ButtonsPanel.Name = "ButtonsPanel";
            this.ButtonsPanel.Size = new System.Drawing.Size(798, 106);
            this.ButtonsPanel.TabIndex = 0;
            // 
            // ConfirmPanel
            // 
            this.ConfirmPanel.Controls.Add(this.ReturnButton);
            this.ConfirmPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.ConfirmPanel.Location = new System.Drawing.Point(598, 0);
            this.ConfirmPanel.Name = "ConfirmPanel";
            this.ConfirmPanel.Padding = new System.Windows.Forms.Padding(15, 30, 30, 30);
            this.ConfirmPanel.Size = new System.Drawing.Size(200, 106);
            this.ConfirmPanel.TabIndex = 0;
            // 
            // ReturnButton
            // 
            this.ReturnButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReturnButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ReturnButton.Location = new System.Drawing.Point(15, 30);
            this.ReturnButton.Name = "ReturnButton";
            this.ReturnButton.Size = new System.Drawing.Size(155, 46);
            this.ReturnButton.TabIndex = 0;
            this.ReturnButton.Text = "Ок";
            this.ReturnButton.UseVisualStyleBackColor = true;
            this.ReturnButton.Click += new System.EventHandler(this.ReturnButton_Click);
            // 
            // ViewProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.AppPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "ViewProductForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "ViewProductForm";
            this.Load += new System.EventHandler(this.ViewProductForm_Load);
            this.AppPanel.ResumeLayout(false);
            this.MainPanel.ResumeLayout(false);
            this.MainPanel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ButtonsPanel.ResumeLayout(false);
            this.ConfirmPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel AppPanel;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label ProductSellerLabel;
        private System.Windows.Forms.Label ProductStockLabel;
        private System.Windows.Forms.TextBox ProductStockTextBox;
        private System.Windows.Forms.TextBox ProductPriceTextBox;
        private System.Windows.Forms.Label ProductPriceLabel;
        private System.Windows.Forms.TextBox ProductDescriptionTextBox;
        private System.Windows.Forms.Label ProductDescriptionLabel;
        private System.Windows.Forms.TextBox ProductNameTextBox;
        private System.Windows.Forms.Label ProductNameLabel;
        private System.Windows.Forms.Panel ButtonsPanel;
        private System.Windows.Forms.Panel ConfirmPanel;
        private System.Windows.Forms.Button ReturnButton;
    }
}