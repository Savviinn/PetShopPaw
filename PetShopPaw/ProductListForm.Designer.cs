namespace PetShopPaw
{
    partial class ProductListForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductListForm));
            this.AppPanel = new System.Windows.Forms.Panel();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.ProductList = new System.Windows.Forms.DataGridView();
            this.HeaderPanel = new System.Windows.Forms.Panel();
            this.LogoPanel = new System.Windows.Forms.Panel();
            this.PersonalAccountPanel = new System.Windows.Forms.Panel();
            this.PersonalAccountButton = new System.Windows.Forms.Button();
            this.ProductCountPanel = new System.Windows.Forms.Panel();
            this.ProductCount = new System.Windows.Forms.Label();
            this.ProductsCountLabel = new System.Windows.Forms.Label();
            this.OwnProductContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SomeoneProductContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.LogoTextLabel = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.AppPanel.SuspendLayout();
            this.MainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ProductList)).BeginInit();
            this.HeaderPanel.SuspendLayout();
            this.LogoPanel.SuspendLayout();
            this.PersonalAccountPanel.SuspendLayout();
            this.ProductCountPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // AppPanel
            // 
            this.AppPanel.Controls.Add(this.MainPanel);
            this.AppPanel.Controls.Add(this.HeaderPanel);
            this.AppPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AppPanel.Location = new System.Drawing.Point(0, 0);
            this.AppPanel.Name = "AppPanel";
            this.AppPanel.Size = new System.Drawing.Size(782, 403);
            this.AppPanel.TabIndex = 0;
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
            // HeaderPanel
            // 
            this.HeaderPanel.Controls.Add(this.LogoPanel);
            this.HeaderPanel.Controls.Add(this.PersonalAccountPanel);
            this.HeaderPanel.Controls.Add(this.ProductCountPanel);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(782, 100);
            this.HeaderPanel.TabIndex = 0;
            // 
            // LogoPanel
            // 
            this.LogoPanel.Controls.Add(this.LogoTextLabel);
            this.LogoPanel.Controls.Add(this.pictureBox1);
            this.LogoPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogoPanel.Location = new System.Drawing.Point(250, 0);
            this.LogoPanel.Name = "LogoPanel";
            this.LogoPanel.Size = new System.Drawing.Size(282, 100);
            this.LogoPanel.TabIndex = 2;
            // 
            // PersonalAccountPanel
            // 
            this.PersonalAccountPanel.Controls.Add(this.PersonalAccountButton);
            this.PersonalAccountPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.PersonalAccountPanel.Location = new System.Drawing.Point(532, 0);
            this.PersonalAccountPanel.Name = "PersonalAccountPanel";
            this.PersonalAccountPanel.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.PersonalAccountPanel.Size = new System.Drawing.Size(250, 100);
            this.PersonalAccountPanel.TabIndex = 1;
            // 
            // PersonalAccountButton
            // 
            this.PersonalAccountButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PersonalAccountButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PersonalAccountButton.Location = new System.Drawing.Point(20, 15);
            this.PersonalAccountButton.Name = "PersonalAccountButton";
            this.PersonalAccountButton.Size = new System.Drawing.Size(210, 70);
            this.PersonalAccountButton.TabIndex = 0;
            this.PersonalAccountButton.Text = "Особистий кабінет";
            this.PersonalAccountButton.UseVisualStyleBackColor = true;
            this.PersonalAccountButton.Click += new System.EventHandler(this.PersonalAccountButton_Click);
            // 
            // ProductCountPanel
            // 
            this.ProductCountPanel.Controls.Add(this.ProductCount);
            this.ProductCountPanel.Controls.Add(this.ProductsCountLabel);
            this.ProductCountPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.ProductCountPanel.Location = new System.Drawing.Point(0, 0);
            this.ProductCountPanel.Name = "ProductCountPanel";
            this.ProductCountPanel.Size = new System.Drawing.Size(250, 100);
            this.ProductCountPanel.TabIndex = 0;
            // 
            // ProductCount
            // 
            this.ProductCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProductCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProductCount.Location = new System.Drawing.Point(0, 61);
            this.ProductCount.Name = "ProductCount";
            this.ProductCount.Size = new System.Drawing.Size(250, 39);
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
            this.ProductsCountLabel.Size = new System.Drawing.Size(250, 61);
            this.ProductsCountLabel.TabIndex = 0;
            this.ProductsCountLabel.Text = "Загальна кількість товарів:";
            this.ProductsCountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OwnProductContextMenuStrip
            // 
            this.OwnProductContextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.OwnProductContextMenuStrip.Name = "contextMenuStrip1";
            this.OwnProductContextMenuStrip.Size = new System.Drawing.Size(61, 4);
            // 
            // SomeoneProductContextMenuStrip
            // 
            this.SomeoneProductContextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.SomeoneProductContextMenuStrip.Name = "contextMenuStrip1";
            this.SomeoneProductContextMenuStrip.Size = new System.Drawing.Size(61, 4);
            // 
            // LogoTextLabel
            // 
            this.LogoTextLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogoTextLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LogoTextLabel.Location = new System.Drawing.Point(100, 0);
            this.LogoTextLabel.Name = "LogoTextLabel";
            this.LogoTextLabel.Size = new System.Drawing.Size(182, 100);
            this.LogoTextLabel.TabIndex = 1;
            this.LogoTextLabel.Text = "PET SHOP\r\nPAW";
            this.LogoTextLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 100);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // ProductListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 403);
            this.Controls.Add(this.AppPanel);
            this.MinimumSize = new System.Drawing.Size(800, 450);
            this.Name = "ProductListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ProductListForm";
            this.Load += new System.EventHandler(this.ProductListForm_Load);
            this.AppPanel.ResumeLayout(false);
            this.MainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ProductList)).EndInit();
            this.HeaderPanel.ResumeLayout(false);
            this.LogoPanel.ResumeLayout(false);
            this.PersonalAccountPanel.ResumeLayout(false);
            this.ProductCountPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel AppPanel;
        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.Panel ProductCountPanel;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Panel PersonalAccountPanel;
        private System.Windows.Forms.Button PersonalAccountButton;
        private System.Windows.Forms.Label ProductsCountLabel;
        private System.Windows.Forms.Label ProductCount;
        private System.Windows.Forms.DataGridView ProductList;
        private System.Windows.Forms.ContextMenuStrip OwnProductContextMenuStrip;
        private System.Windows.Forms.Panel LogoPanel;
        private System.Windows.Forms.ContextMenuStrip SomeoneProductContextMenuStrip;
        private System.Windows.Forms.Label LogoTextLabel;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}