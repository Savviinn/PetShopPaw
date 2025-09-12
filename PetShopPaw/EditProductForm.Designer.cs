namespace PetShopPaw
{
    partial class EditProductForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.ConfirmAddProductButton = new System.Windows.Forms.Button();
            this.ConfirmPanel = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ProductStockLabel = new System.Windows.Forms.Label();
            this.ProductPriceLabel = new System.Windows.Forms.Label();
            this.ProductDescriptionTextBox = new System.Windows.Forms.TextBox();
            this.CancelAddProductButton = new System.Windows.Forms.Button();
            this.ProductDescriptionLabel = new System.Windows.Forms.Label();
            this.ProductNameLabel = new System.Windows.Forms.Label();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.ProductNameTextBox = new System.Windows.Forms.TextBox();
            this.AppPanel = new System.Windows.Forms.Panel();
            this.ButtonsPanel = new System.Windows.Forms.Panel();
            this.CancelPanel = new System.Windows.Forms.Panel();
            this.ProductPriceNumeric = new System.Windows.Forms.NumericUpDown();
            this.ProductStockNumeric = new System.Windows.Forms.NumericUpDown();
            this.ConfirmPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.MainPanel.SuspendLayout();
            this.AppPanel.SuspendLayout();
            this.ButtonsPanel.SuspendLayout();
            this.CancelPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ProductPriceNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductStockNumeric)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(738, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Редагування товару";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ConfirmAddProductButton
            // 
            this.ConfirmAddProductButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ConfirmAddProductButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ConfirmAddProductButton.Location = new System.Drawing.Point(15, 30);
            this.ConfirmAddProductButton.Name = "ConfirmAddProductButton";
            this.ConfirmAddProductButton.Size = new System.Drawing.Size(155, 46);
            this.ConfirmAddProductButton.TabIndex = 0;
            this.ConfirmAddProductButton.Text = "Підтвердження";
            this.ConfirmAddProductButton.UseVisualStyleBackColor = true;
            this.ConfirmAddProductButton.Click += new System.EventHandler(this.ConfirmAddProductButton_Click);
            // 
            // ConfirmPanel
            // 
            this.ConfirmPanel.Controls.Add(this.ConfirmAddProductButton);
            this.ConfirmPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.ConfirmPanel.Location = new System.Drawing.Point(598, 0);
            this.ConfirmPanel.Name = "ConfirmPanel";
            this.ConfirmPanel.Padding = new System.Windows.Forms.Padding(15, 30, 30, 30);
            this.ConfirmPanel.Size = new System.Drawing.Size(200, 106);
            this.ConfirmPanel.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(30, 30);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(738, 37);
            this.panel1.TabIndex = 8;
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
            this.ProductDescriptionTextBox.Location = new System.Drawing.Point(230, 120);
            this.ProductDescriptionTextBox.Multiline = true;
            this.ProductDescriptionTextBox.Name = "ProductDescriptionTextBox";
            this.ProductDescriptionTextBox.Size = new System.Drawing.Size(530, 97);
            this.ProductDescriptionTextBox.TabIndex = 3;
            // 
            // CancelAddProductButton
            // 
            this.CancelAddProductButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelAddProductButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CancelAddProductButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CancelAddProductButton.Location = new System.Drawing.Point(15, 30);
            this.CancelAddProductButton.Name = "CancelAddProductButton";
            this.CancelAddProductButton.Size = new System.Drawing.Size(170, 46);
            this.CancelAddProductButton.TabIndex = 0;
            this.CancelAddProductButton.Text = "Відміна";
            this.CancelAddProductButton.UseVisualStyleBackColor = true;
            this.CancelAddProductButton.Click += new System.EventHandler(this.CancelAddProductButton_Click);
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
            // MainPanel
            // 
            this.MainPanel.Controls.Add(this.ProductStockNumeric);
            this.MainPanel.Controls.Add(this.ProductPriceNumeric);
            this.MainPanel.Controls.Add(this.panel1);
            this.MainPanel.Controls.Add(this.ProductStockLabel);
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
            // ProductNameTextBox
            // 
            this.ProductNameTextBox.Location = new System.Drawing.Point(230, 80);
            this.ProductNameTextBox.Margin = new System.Windows.Forms.Padding(10);
            this.ProductNameTextBox.MaxLength = 100;
            this.ProductNameTextBox.Name = "ProductNameTextBox";
            this.ProductNameTextBox.Size = new System.Drawing.Size(530, 27);
            this.ProductNameTextBox.TabIndex = 1;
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
            this.AppPanel.TabIndex = 1;
            // 
            // ButtonsPanel
            // 
            this.ButtonsPanel.Controls.Add(this.CancelPanel);
            this.ButtonsPanel.Controls.Add(this.ConfirmPanel);
            this.ButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonsPanel.Location = new System.Drawing.Point(0, 342);
            this.ButtonsPanel.Name = "ButtonsPanel";
            this.ButtonsPanel.Size = new System.Drawing.Size(798, 106);
            this.ButtonsPanel.TabIndex = 0;
            // 
            // CancelPanel
            // 
            this.CancelPanel.Controls.Add(this.CancelAddProductButton);
            this.CancelPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.CancelPanel.Location = new System.Drawing.Point(398, 0);
            this.CancelPanel.Name = "CancelPanel";
            this.CancelPanel.Padding = new System.Windows.Forms.Padding(15, 30, 15, 30);
            this.CancelPanel.Size = new System.Drawing.Size(200, 106);
            this.CancelPanel.TabIndex = 1;
            // 
            // ProductPriceNumeric
            // 
            this.ProductPriceNumeric.Location = new System.Drawing.Point(230, 231);
            this.ProductPriceNumeric.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            131072});
            this.ProductPriceNumeric.Name = "ProductPriceNumeric";
            this.ProductPriceNumeric.Size = new System.Drawing.Size(530, 27);
            this.ProductPriceNumeric.TabIndex = 9;
            this.ProductPriceNumeric.ThousandsSeparator = true;
            // 
            // ProductStockNumeric
            // 
            this.ProductStockNumeric.Location = new System.Drawing.Point(230, 278);
            this.ProductStockNumeric.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.ProductStockNumeric.Name = "ProductStockNumeric";
            this.ProductStockNumeric.Size = new System.Drawing.Size(530, 27);
            this.ProductStockNumeric.TabIndex = 10;
            this.ProductStockNumeric.ThousandsSeparator = true;
            // 
            // EditProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.AppPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "EditProductForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "EditProductForm";
            this.Load += new System.EventHandler(this.EditProductForm_Load);
            this.ConfirmPanel.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.MainPanel.ResumeLayout(false);
            this.MainPanel.PerformLayout();
            this.AppPanel.ResumeLayout(false);
            this.ButtonsPanel.ResumeLayout(false);
            this.CancelPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ProductPriceNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductStockNumeric)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button ConfirmAddProductButton;
        private System.Windows.Forms.Panel ConfirmPanel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label ProductStockLabel;
        private System.Windows.Forms.Label ProductPriceLabel;
        private System.Windows.Forms.TextBox ProductDescriptionTextBox;
        private System.Windows.Forms.Button CancelAddProductButton;
        private System.Windows.Forms.Label ProductDescriptionLabel;
        private System.Windows.Forms.Label ProductNameLabel;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.TextBox ProductNameTextBox;
        private System.Windows.Forms.Panel AppPanel;
        private System.Windows.Forms.Panel ButtonsPanel;
        private System.Windows.Forms.Panel CancelPanel;
        private System.Windows.Forms.NumericUpDown ProductPriceNumeric;
        private System.Windows.Forms.NumericUpDown ProductStockNumeric;
    }
}