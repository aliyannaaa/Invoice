namespace WinFormsAppTrial
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            label1 = new Label();
            label2 = new Label();
            cmbProductName = new ComboBox();
            txtPrice = new TextBox();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            productname = new DataGridViewTextBoxColumn();
            price = new DataGridViewTextBoxColumn();
            qty = new DataGridViewTextBoxColumn();
            amount = new DataGridViewTextBoxColumn();
            invno = new DataGridViewTextBoxColumn();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label5 = new Label();
            textBox3 = new TextBox();
            label6 = new Label();
            button2 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F);
            label1.Location = new Point(48, 123);
            label1.Name = "label1";
            label1.Size = new Size(92, 17);
            label1.TabIndex = 0;
            label1.Text = "Product Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F);
            label2.Location = new Point(512, 123);
            label2.Name = "label2";
            label2.Size = new Size(36, 17);
            label2.TabIndex = 1;
            label2.Text = "Price";
            // 
            // cmbProductName
            // 
            cmbProductName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProductName.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbProductName.Font = new Font("Segoe UI", 9.75F);
            cmbProductName.FormattingEnabled = true;
            cmbProductName.Items.AddRange(new object[] { "Keyboard", "Mouse", "Mouse Pad", "Monitor", "Printer", "Scanner-202", "Scanner-501", "SMPS", "VGA Cable", "Processor", "Printer-101", "Printer-201", "HP Printer - TBZ202", "HP Printer -BP5000", "TVS Printer - AN300", "Dell KeyBoard", "HP KeyBoard", "Dell LED Monitor", "ACER LED Monitor", "Intel i3 Processor", "Intel i5 Processor", "Intel i8 Processor", "AMD Processor", "Intex Speakers 5.1", "Intex Speakers 2.1" });
            cmbProductName.Location = new Point(149, 119);
            cmbProductName.Name = "cmbProductName";
            cmbProductName.Size = new Size(357, 25);
            cmbProductName.TabIndex = 2;
            cmbProductName.Text = " ";
            // 
            // txtPrice
            // 
            txtPrice.Font = new Font("Segoe UI", 9.75F);
            txtPrice.Location = new Point(559, 119);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(100, 25);
            txtPrice.TabIndex = 3;
            txtPrice.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9.75F);
            button1.Location = new Point(699, 120);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { productname, price, qty, amount, invno });
            dataGridView1.ImeMode = ImeMode.NoControl;
            dataGridView1.Location = new Point(22, 166);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(800, 202);
            dataGridView1.TabIndex = 5;
            dataGridView1.TabStop = false;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.RowEnter += dataGridView1_RowEnter;
            // 
            // productname
            // 
            productname.FillWeight = 81.7158F;
            productname.HeaderText = "ProductName";
            productname.Name = "productname";
            // 
            // price
            // 
            price.FillWeight = 81.7158F;
            price.HeaderText = "ProductPrice";
            price.Name = "price";
            // 
            // qty
            // 
            qty.FillWeight = 81.7158F;
            qty.HeaderText = "Qty";
            qty.Name = "qty";
            // 
            // amount
            // 
            amount.FillWeight = 81.7158F;
            amount.HeaderText = "Amount";
            amount.Name = "amount";
            // 
            // invno
            // 
            invno.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            invno.HeaderText = "InvNo";
            invno.Name = "invno";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Courier New", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(373, 51);
            label3.Name = "label3";
            label3.Size = new Size(133, 32);
            label3.TabIndex = 6;
            label3.Text = "Invoice";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F);
            label4.Location = new Point(453, 378);
            label4.Name = "label4";
            label4.Size = new Size(60, 17);
            label4.TabIndex = 7;
            label4.Text = "Total Qty";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 9.75F);
            textBox1.Location = new Point(519, 374);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(100, 25);
            textBox1.TabIndex = 8;
            textBox1.TabStop = false;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 9.75F);
            textBox2.Location = new Point(722, 374);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(100, 25);
            textBox2.TabIndex = 10;
            textBox2.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F);
            label5.Location = new Point(634, 377);
            label5.Name = "label5";
            label5.Size = new Size(85, 17);
            label5.TabIndex = 9;
            label5.Text = "Total Amount";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(149, 86);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(108, 23);
            textBox3.TabIndex = 11;
            textBox3.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(65, 87);
            label6.Name = "label6";
            label6.Size = new Size(46, 17);
            label6.TabIndex = 12;
            label6.Text = "Inv No";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(666, 416);
            button2.Name = "button2";
            button2.Size = new Size(131, 36);
            button2.TabIndex = 13;
            button2.Text = "Save Invoice";
            button2.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(222, 98, 98);
            flowLayoutPanel1.BackgroundImageLayout = ImageLayout.None;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(847, 27);
            flowLayoutPanel1.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(847, 488);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(button2);
            Controls.Add(label6);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(txtPrice);
            Controls.Add(cmbProductName);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cmbProductName;
        private TextBox txtPrice;
        private Button button1;
        private DataGridView dataGridView1;
        private Label label3;
        private DataGridViewTextBoxColumn productname;
        private DataGridViewTextBoxColumn price;
        private DataGridViewTextBoxColumn qty;
        private DataGridViewTextBoxColumn amount;
        private DataGridViewTextBoxColumn invno;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label5;
        private TextBox textBox3;
        private Label label6;
        private Button button2;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
