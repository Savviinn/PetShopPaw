namespace PetShopPaw
{
    partial class PersonalAccountForm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ProductList = new System.Windows.Forms.DataGridView();
            this.AppPanel = new System.Windows.Forms.Panel();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.HeaderPanel = new System.Windows.Forms.Panel();
            this.LogoPanel = new System.Windows.Forms.Panel();
            this.AddProductButton = new System.Windows.Forms.Button();
            this.ReturnPanel = new System.Windows.Forms.Panel();
            this.ReturnButton = new System.Windows.Forms.Button();
            this.ProductCountPanel = new System.Windows.Forms.Panel();
            this.ProductCount = new System.Windows.Forms.Label();
            this.ProductsCountLabel = new System.Windows.Forms.Label();
            this.ProductContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ProductList)).BeginInit();
            this.AppPanel.SuspendLayout();
            this.MainPanel.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            this.LogoPanel.SuspendLayout();
            this.ReturnPanel.SuspendLayout();
            this.ProductCountPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // ProductList
            // 
            this.ProductList.AllowUserToAddRows = false;
            this.ProductList.AllowUserToDeleteRows = false;
            this.ProductList.AllowUserToResizeRows = false;
            this.ProductList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.ProductList.BackgroundColor = System.Drawing.SystemColors.Control;
            this.ProductList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ProductList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ProductList.DefaultCellStyle = dataGridViewCellStyle1;
            this.ProductList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProductList.GridColor = System.Drawing.SystemColors.ControlLight;
            this.ProductList.Location = new System.Drawing.Point(0, 0);
            this.ProductList.Name = "ProductList";
            this.ProductList.ReadOnly = true;
            this.ProductList.RowHeadersVisible = false;
            this.ProductList.RowHeadersWidth = 51;
            this.ProductList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.ProductList.RowTemplate.Height = 24;
            this.ProductList.Size = new System.Drawing.Size(782, 303);
            this.ProductList.TabIndex = 0;
            this.ProductList.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.ProductList_CellMouseDown);
            // 
            // AppPanel
            // 
            this.AppPanel.Controls.Add(this.MainPanel);
            this.AppPanel.Controls.Add(this.HeaderPanel);
            this.AppPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AppPanel.Location = new System.Drawing.Point(0, 0);
            this.AppPanel.Name = "AppPanel";
            this.AppPanel.Size = new System.Drawing.Size(782, 403);
            this.AppPanel.TabIndex = 1;
            // 
            // MainPanel
            // 
            this.MainPanel.Controls.Add(this.ProductList);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(0, 100);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(782, 303);
            this.MainPanel.TabIndex = 1;
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.Controls.Add(this.LogoPanel);
            this.HeaderPanel.Controls.Add(this.ReturnPanel);
            this.HeaderPanel.Controls.Add(this.ProductCountPanel);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(782, 100);
            this.HeaderPanel.TabIndex = 0;
            // 
            // LogoPanel
            // 
            this.LogoPanel.Controls.Add(this.AddProductButton);
            this.LogoPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogoPanel.Location = new System.Drawing.Point(282, 0);
            this.LogoPanel.Name = "LogoPanel";
            this.LogoPanel.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.LogoPanel.Size = new System.Drawing.Size(250, 100);
            this.LogoPanel.TabIndex = 2;
            // 
            // AddProductButton
            // 
            this.AddProductButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AddProductButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddProductButton.Location = new System.Drawing.Point(20, 15);
            this.AddProductButton.Name = "AddProductButton";
            this.AddProductButton.Size = new System.Drawing.Size(210, 70);
            this.AddProductButton.TabIndex = 0;
            this.AddProductButton.Text = "Додати товар";
            this.AddProductButton.UseVisualStyleBackColor = true;
            this.AddProductButton.Click += new System.EventHandler(this.AddProductButton_Click);
            // 
            // ReturnPanel
            // 
            this.ReturnPanel.Controls.Add(this.ReturnButton);
            this.ReturnPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.ReturnPanel.Location = new System.Drawing.Point(532, 0);
            this.ReturnPanel.Name = "ReturnPanel";
            this.ReturnPanel.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.ReturnPanel.Size = new System.Drawing.Size(250, 100);
            this.ReturnPanel.TabIndex = 1;
            // 
            // ReturnButton
            // 
            this.ReturnButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReturnButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ReturnButton.Location = new System.Drawing.Point(20, 15);
            this.ReturnButton.Name = "ReturnButton";
            this.ReturnButton.Size = new System.Drawing.Size(210, 70);
            this.ReturnButton.TabIndex = 0;
            this.ReturnButton.Text = "Повернутися на головну";
            this.ReturnButton.UseVisualStyleBackColor = true;
            this.ReturnButton.Click += new System.EventHandler(this.ReturnButton_Click);
            // 
            // ProductCountPanel
            // 
            this.ProductCountPanel.Controls.Add(this.ProductCount);
            this.ProductCountPanel.Controls.Add(this.ProductsCountLabel);
            this.ProductCountPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.ProductCountPanel.Location = new System.Drawing.Point(0, 0);
            this.ProductCountPanel.Name = "ProductCountPanel";
            this.ProductCountPanel.Size = new System.Drawing.Size(282, 100);
            this.ProductCountPanel.TabIndex = 0;
            // 
            // ProductCount
            // 
            this.ProductCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProductCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProductCount.Location = new System.Drawing.Point(0, 61);
            this.ProductCount.Name = "ProductCount";
            this.ProductCount.Size = new System.Drawing.Size(282, 39);
            this.ProductCount.TabIndex = 1;
            this.ProductCount.Text = "0";
            this.ProductCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProductsCountLabel
            // 
            this.ProductsCountLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ProductsCountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProductsCountLabel.Location = new System.Drawing.Point(0, 0);
            this.ProductsCountLabel.Name = "ProductsCountLabel";
            this.ProductsCountLabel.Size = new System.Drawing.Size(282, 61);
            this.ProductsCountLabel.TabIndex = 0;
            this.ProductsCountLabel.Text = "Загальна кількість товарів:";
            this.ProductsCountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProductContextMenuStrip
            // 
            this.ProductContextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ProductContextMenuStrip.Name = "contextMenuStrip1";
            this.ProductContextMenuStrip.Size = new System.Drawing.Size(61, 4);
            // 
            // PersonalAccountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 403);
            this.Controls.Add(this.AppPanel);
            this.MinimumSize = new System.Drawing.Size(800, 450);
            this.Name = "PersonalAccountForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Особистий кабінет";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PersonalAccountForm_FormClosed);
            this.Load += new System.EventHandler(this.PersonalAccountForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ProductList)).EndInit();
            this.AppPanel.ResumeLayout(false);
            this.MainPanel.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            this.LogoPanel.ResumeLayout(false);
            this.ReturnPanel.ResumeLayout(false);
            this.ProductCountPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView ProductList;
        private System.Windows.Forms.Panel AppPanel;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.Panel LogoPanel;
        private System.Windows.Forms.Panel ReturnPanel;
        private System.Windows.Forms.Button ReturnButton;
        private System.Windows.Forms.Panel ProductCountPanel;
        private System.Windows.Forms.Label ProductCount;
        private System.Windows.Forms.Label ProductsCountLabel;
        private System.Windows.Forms.ContextMenuStrip ProductContextMenuStrip;
        private System.Windows.Forms.Button AddProductButton;
    }
}