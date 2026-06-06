namespace CSVAccounting_Project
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            cblsIncome = new CheckBox();
            cmbCategory = new ComboBox();
            label3 = new Label();
            nudAmount = new NumericUpDown();
            label2 = new Label();
            txtNote = new TextBox();
            label1 = new Label();
            dtpDate = new DateTimePicker();
            panel3 = new Panel();
            lblOutgoing = new Label();
            lblIncoming = new Label();
            btnClear = new Button();
            btnLoad = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnSave = new Button();
            btnAdd = new Button();
            panel2 = new Panel();
            dgvItems = new DataGridView();
            dateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            noteDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoryTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            isIncomeDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            itemBindingSource = new BindingSource(components);
            lblTotal = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAmount).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)itemBindingSource).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(cblsIncome);
            panel1.Controls.Add(cmbCategory);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(nudAmount);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtNote);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dtpDate);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(834, 48);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // cblsIncome
            // 
            cblsIncome.AutoSize = true;
            cblsIncome.Font = new Font("Microsoft JhengHei UI", 12F);
            cblsIncome.Location = new Point(733, 9);
            cblsIncome.Name = "cblsIncome";
            cblsIncome.Size = new Size(60, 24);
            cblsIncome.TabIndex = 7;
            cblsIncome.Text = "收入";
            cblsIncome.UseVisualStyleBackColor = true;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(606, 11);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(121, 23);
            cmbCategory.TabIndex = 6;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft JhengHei UI", 12F);
            label3.Location = new Point(569, 11);
            label3.Name = "label3";
            label3.Size = new Size(41, 20);
            label3.TabIndex = 5;
            label3.Text = "類別";
            // 
            // nudAmount
            // 
            nudAmount.Location = new Point(443, 11);
            nudAmount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudAmount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAmount.Name = "nudAmount";
            nudAmount.Size = new Size(120, 23);
            nudAmount.TabIndex = 4;
            nudAmount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft JhengHei UI", 12F);
            label2.Location = new Point(406, 11);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 3;
            label2.Text = "金額";
            // 
            // txtNote
            // 
            txtNote.Location = new Point(254, 11);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(146, 23);
            txtNote.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft JhengHei UI", 12F);
            label1.Location = new Point(217, 11);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 1;
            label1.Text = "項目";
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(11, 11);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(200, 23);
            dtpDate.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(lblTotal);
            panel3.Controls.Add(lblOutgoing);
            panel3.Controls.Add(lblIncoming);
            panel3.Controls.Add(btnClear);
            panel3.Controls.Add(btnLoad);
            panel3.Controls.Add(btnDelete);
            panel3.Controls.Add(btnUpdate);
            panel3.Controls.Add(btnSave);
            panel3.Controls.Add(btnAdd);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 414);
            panel3.Name = "panel3";
            panel3.Size = new Size(834, 47);
            panel3.TabIndex = 2;
            // 
            // lblOutgoing
            // 
            lblOutgoing.AutoSize = true;
            lblOutgoing.Location = new Point(311, 28);
            lblOutgoing.Name = "lblOutgoing";
            lblOutgoing.Size = new Size(31, 15);
            lblOutgoing.TabIndex = 7;
            lblOutgoing.Text = "支出";
            // 
            // lblIncoming
            // 
            lblIncoming.AutoSize = true;
            lblIncoming.Location = new Point(311, 7);
            lblIncoming.Name = "lblIncoming";
            lblIncoming.Size = new Size(31, 15);
            lblIncoming.TabIndex = 6;
            lblIncoming.Text = "收入";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(517, 7);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 38);
            btnClear.TabIndex = 5;
            btnClear.Text = "清除";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(203, 3);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 38);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "讀取";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(717, 7);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 38);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "刪除";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(617, 7);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 38);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "更新";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(103, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 38);
            btnSave.TabIndex = 1;
            btnSave.Text = "存檔";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(3, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 38);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "新增";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvItems);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 48);
            panel2.Name = "panel2";
            panel2.Size = new Size(834, 366);
            panel2.TabIndex = 3;
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoGenerateColumns = false;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Columns.AddRange(new DataGridViewColumn[] { dateDataGridViewTextBoxColumn, noteDataGridViewTextBoxColumn, amountDataGridViewTextBoxColumn, categoryTypeDataGridViewTextBoxColumn, isIncomeDataGridViewCheckBoxColumn });
            dgvItems.DataSource = itemBindingSource;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.Location = new Point(0, 0);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.Size = new Size(834, 366);
            dgvItems.TabIndex = 0;
            dgvItems.CellDoubleClick += dgvItems_CellDoubleClick;
            // 
            // dateDataGridViewTextBoxColumn
            // 
            dateDataGridViewTextBoxColumn.DataPropertyName = "Date";
            dateDataGridViewTextBoxColumn.HeaderText = "日期";
            dateDataGridViewTextBoxColumn.Name = "dateDataGridViewTextBoxColumn";
            dateDataGridViewTextBoxColumn.ReadOnly = true;
            dateDataGridViewTextBoxColumn.Width = 150;
            // 
            // noteDataGridViewTextBoxColumn
            // 
            noteDataGridViewTextBoxColumn.DataPropertyName = "Note";
            noteDataGridViewTextBoxColumn.HeaderText = "項目";
            noteDataGridViewTextBoxColumn.Name = "noteDataGridViewTextBoxColumn";
            noteDataGridViewTextBoxColumn.ReadOnly = true;
            noteDataGridViewTextBoxColumn.Width = 200;
            // 
            // amountDataGridViewTextBoxColumn
            // 
            amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            amountDataGridViewTextBoxColumn.HeaderText = "金額";
            amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            amountDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // categoryTypeDataGridViewTextBoxColumn
            // 
            categoryTypeDataGridViewTextBoxColumn.DataPropertyName = "CategoryType";
            categoryTypeDataGridViewTextBoxColumn.HeaderText = "類別";
            categoryTypeDataGridViewTextBoxColumn.Name = "categoryTypeDataGridViewTextBoxColumn";
            categoryTypeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // isIncomeDataGridViewCheckBoxColumn
            // 
            isIncomeDataGridViewCheckBoxColumn.DataPropertyName = "IsIncome";
            isIncomeDataGridViewCheckBoxColumn.HeaderText = "收入";
            isIncomeDataGridViewCheckBoxColumn.Name = "isIncomeDataGridViewCheckBoxColumn";
            isIncomeDataGridViewCheckBoxColumn.ReadOnly = true;
            isIncomeDataGridViewCheckBoxColumn.Width = 75;
            // 
            // itemBindingSource
            // 
            itemBindingSource.DataSource = typeof(Item);
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(425, 15);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(31, 15);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "結餘";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 461);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CSV記帳app";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAmount).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)itemBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel3;
        private Label label2;
        private TextBox txtNote;
        private Label label1;
        private DateTimePicker dtpDate;
        private ComboBox cmbCategory;
        private Label label3;
        private NumericUpDown nudAmount;
        private CheckBox cblsIncome;
        private Panel panel2;
        private Button btnClear;
        private Button btnLoad;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnSave;
        private Button btnAdd;
        private DataGridView dgvItems;
        private BindingSource itemBindingSource;
        private DataGridViewTextBoxColumn dateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn noteDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn categoryTypeDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn isIncomeDataGridViewCheckBoxColumn;
        private Label lblOutgoing;
        private Label lblIncoming;
        private Label lblTotal;
    }
}
