namespace DepreciationForm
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
            tabControl1 = new TabControl();
            tabInstructions = new TabPage();
            txbInstructions = new TextBox();
            lblInstructionsTitle = new Label();
            tabInventory = new TabPage();
            btnRemoveItem = new Button();
            btnAddItem = new Button();
            groupBoxDepreciationType = new GroupBox();
            rbDoubleDeclining = new RadioButton();
            rbStraightLine = new RadioButton();
            dtpOutInventory = new DateTimePicker();
            lblOutInventory = new Label();
            dtpInInventory = new DateTimePicker();
            lblInInventory = new Label();
            txbLifeYears = new TextBox();
            lblLifeYears = new Label();
            txbEndValue = new TextBox();
            lblEndValue = new Label();
            txbStartValue = new TextBox();
            lblStartValue = new Label();
            txbTitle = new TextBox();
            lblTitle = new Label();
            lbInventory = new ListBox();
            tabSummary = new TabPage();
            txbSummary = new TextBox();
            btnCalculateTotal = new Button();
            tabControl1.SuspendLayout();
            tabInstructions.SuspendLayout();
            tabInventory.SuspendLayout();
            groupBoxDepreciationType.SuspendLayout();
            tabSummary.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabInstructions);
            tabControl1.Controls.Add(tabInventory);
            tabControl1.Controls.Add(tabSummary);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(900, 600);
            tabControl1.TabIndex = 0;
            // 
            // tabInstructions
            // 
            tabInstructions.Controls.Add(txbInstructions);
            tabInstructions.Controls.Add(lblInstructionsTitle);
            tabInstructions.Location = new Point(4, 29);
            tabInstructions.Name = "tabInstructions";
            tabInstructions.Padding = new Padding(3);
            tabInstructions.Size = new Size(892, 567);
            tabInstructions.TabIndex = 0;
            tabInstructions.Text = "Instructions";
            tabInstructions.UseVisualStyleBackColor = true;
            // 
            // txbInstructions
            // 
            txbInstructions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txbInstructions.Location = new Point(20, 60);
            txbInstructions.Multiline = true;
            txbInstructions.Name = "txbInstructions";
            txbInstructions.ReadOnly = true;
            txbInstructions.ScrollBars = ScrollBars.Vertical;
            txbInstructions.Size = new Size(850, 490);
            txbInstructions.TabIndex = 1;
            // 
            // lblInstructionsTitle
            // 
            lblInstructionsTitle.AutoSize = true;
            lblInstructionsTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblInstructionsTitle.Location = new Point(20, 15);
            lblInstructionsTitle.Name = "lblInstructionsTitle";
            lblInstructionsTitle.Size = new Size(369, 37);
            lblInstructionsTitle.TabIndex = 0;
            lblInstructionsTitle.Text = "Depreciation Calculator";
            // 
            // tabInventory
            // 
            tabInventory.Controls.Add(btnRemoveItem);
            tabInventory.Controls.Add(btnAddItem);
            tabInventory.Controls.Add(groupBoxDepreciationType);
            tabInventory.Controls.Add(dtpOutInventory);
            tabInventory.Controls.Add(lblOutInventory);
            tabInventory.Controls.Add(dtpInInventory);
            tabInventory.Controls.Add(lblInInventory);
            tabInventory.Controls.Add(txbLifeYears);
            tabInventory.Controls.Add(lblLifeYears);
            tabInventory.Controls.Add(txbEndValue);
            tabInventory.Controls.Add(lblEndValue);
            tabInventory.Controls.Add(txbStartValue);
            tabInventory.Controls.Add(lblStartValue);
            tabInventory.Controls.Add(txbTitle);
            tabInventory.Controls.Add(lblTitle);
            tabInventory.Controls.Add(lbInventory);
            tabInventory.Location = new Point(4, 29);
            tabInventory.Name = "tabInventory";
            tabInventory.Padding = new Padding(3);
            tabInventory.Size = new Size(892, 567);
            tabInventory.TabIndex = 1;
            tabInventory.Text = "Inventory";
            tabInventory.UseVisualStyleBackColor = true;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.Location = new Point(500, 510);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(200, 35);
            btnRemoveItem.TabIndex = 15;
            btnRemoveItem.Text = "Remove Selected Item";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(500, 465);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(200, 35);
            btnAddItem.TabIndex = 14;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // groupBoxDepreciationType
            // 
            groupBoxDepreciationType.Controls.Add(rbDoubleDeclining);
            groupBoxDepreciationType.Controls.Add(rbStraightLine);
            groupBoxDepreciationType.Location = new Point(500, 330);
            groupBoxDepreciationType.Name = "groupBoxDepreciationType";
            groupBoxDepreciationType.Size = new Size(360, 120);
            groupBoxDepreciationType.TabIndex = 13;
            groupBoxDepreciationType.TabStop = false;
            groupBoxDepreciationType.Text = "Depreciation Type";
            // 
            // rbDoubleDeclining
            // 
            rbDoubleDeclining.AutoSize = true;
            rbDoubleDeclining.Location = new Point(20, 70);
            rbDoubleDeclining.Name = "rbDoubleDeclining";
            rbDoubleDeclining.Size = new Size(222, 24);
            rbDoubleDeclining.TabIndex = 1;
            rbDoubleDeclining.Text = "Double-Declining Balance";
            rbDoubleDeclining.UseVisualStyleBackColor = true;
            // 
            // rbStraightLine
            // 
            rbStraightLine.AutoSize = true;
            rbStraightLine.Checked = true;
            rbStraightLine.Location = new Point(20, 35);
            rbStraightLine.Name = "rbStraightLine";
            rbStraightLine.Size = new Size(121, 24);
            rbStraightLine.TabIndex = 0;
            rbStraightLine.TabStop = true;
            rbStraightLine.Text = "Straight-Line";
            rbStraightLine.UseVisualStyleBackColor = true;
            // 
            // dtpOutInventory
            // 
            dtpOutInventory.Location = new Point(500, 280);
            dtpOutInventory.Name = "dtpOutInventory";
            dtpOutInventory.Size = new Size(360, 27);
            dtpOutInventory.TabIndex = 12;
            // 
            // lblOutInventory
            // 
            lblOutInventory.AutoSize = true;
            lblOutInventory.Location = new Point(500, 255);
            lblOutInventory.Name = "lblOutInventory";
            lblOutInventory.Size = new Size(159, 20);
            lblOutInventory.TabIndex = 11;
            lblOutInventory.Text = "Date Out of Inventory:";
            // 
            // dtpInInventory
            // 
            dtpInInventory.Location = new Point(500, 215);
            dtpInInventory.Name = "dtpInInventory";
            dtpInInventory.Size = new Size(360, 27);
            dtpInInventory.TabIndex = 10;
            // 
            // lblInInventory
            // 
            lblInInventory.AutoSize = true;
            lblInInventory.Location = new Point(500, 190);
            lblInInventory.Name = "lblInInventory";
            lblInInventory.Size = new Size(150, 20);
            lblInInventory.TabIndex = 9;
            lblInInventory.Text = "Date Into Inventory:";
            // 
            // txbLifeYears
            // 
            txbLifeYears.Location = new Point(500, 150);
            txbLifeYears.Name = "txbLifeYears";
            txbLifeYears.Size = new Size(360, 27);
            txbLifeYears.TabIndex = 8;
            // 
            // lblLifeYears
            // 
            lblLifeYears.AutoSize = true;
            lblLifeYears.Location = new Point(500, 125);
            lblLifeYears.Name = "lblLifeYears";
            lblLifeYears.Size = new Size(114, 20);
            lblLifeYears.TabIndex = 7;
            lblLifeYears.Text = "Life (in years):";
            // 
            // txbEndValue
            // 
            txbEndValue.Location = new Point(500, 85);
            txbEndValue.Name = "txbEndValue";
            txbEndValue.Size = new Size(360, 27);
            txbEndValue.TabIndex = 6;
            // 
            // lblEndValue
            // 
            lblEndValue.AutoSize = true;
            lblEndValue.Location = new Point(500, 60);
            lblEndValue.Name = "lblEndValue";
            lblEndValue.Size = new Size(158, 20);
            lblEndValue.TabIndex = 5;
            lblEndValue.Text = "End/Salvage Value ($):";
            // 
            // txbStartValue
            // 
            txbStartValue.Location = new Point(500, 20);
            txbStartValue.Name = "txbStartValue";
            txbStartValue.Size = new Size(360, 27);
            txbStartValue.TabIndex = 4;
            // 
            // lblStartValue
            // 
            lblStartValue.AutoSize = true;
            lblStartValue.Location = new Point(320, 23);
            lblStartValue.Name = "lblStartValue";
            lblStartValue.Size = new Size(117, 20);
            lblStartValue.TabIndex = 3;
            lblStartValue.Text = "Start Value ($):";
            // 
            // txbTitle
            // 
            txbTitle.Location = new Point(20, 20);
            txbTitle.Name = "txbTitle";
            txbTitle.Size = new Size(280, 27);
            txbTitle.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, -5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(81, 20);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Item Title:";
            // 
            // lbInventory
            // 
            lbInventory.FormattingEnabled = true;
            lbInventory.Location = new Point(20, 60);
            lbInventory.Name = "lbInventory";
            lbInventory.Size = new Size(450, 484);
            lbInventory.TabIndex = 0;
            lbInventory.DoubleClick += lbInventory_DoubleClick;
            // 
            // tabSummary
            // 
            tabSummary.Controls.Add(txbSummary);
            tabSummary.Controls.Add(btnCalculateTotal);
            tabSummary.Location = new Point(4, 29);
            tabSummary.Name = "tabSummary";
            tabSummary.Size = new Size(892, 567);
            tabSummary.TabIndex = 2;
            tabSummary.Text = "Summary";
            tabSummary.UseVisualStyleBackColor = true;
            // 
            // txbSummary
            // 
            txbSummary.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txbSummary.Location = new Point(20, 70);
            txbSummary.Multiline = true;
            txbSummary.Name = "txbSummary";
            txbSummary.ReadOnly = true;
            txbSummary.ScrollBars = ScrollBars.Vertical;
            txbSummary.Size = new Size(850, 480);
            txbSummary.TabIndex = 1;
            // 
            // btnCalculateTotal
            // 
            btnCalculateTotal.Location = new Point(20, 20);
            btnCalculateTotal.Name = "btnCalculateTotal";
            btnCalculateTotal.Size = new Size(250, 35);
            btnCalculateTotal.TabIndex = 0;
            btnCalculateTotal.Text = "Calculate Inventory Total";
            btnCalculateTotal.UseVisualStyleBackColor = true;
            btnCalculateTotal.Click += btnCalculateTotal_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Depreciation Calculator";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabInstructions.ResumeLayout(false);
            tabInstructions.PerformLayout();
            tabInventory.ResumeLayout(false);
            tabInventory.PerformLayout();
            groupBoxDepreciationType.ResumeLayout(false);
            groupBoxDepreciationType.PerformLayout();
            tabSummary.ResumeLayout(false);
            tabSummary.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabInstructions;
        private TabPage tabInventory;
        private TabPage tabSummary;
        private Label lblInstructionsTitle;
        private TextBox txbInstructions;
        private ListBox lbInventory;
        private Label lblTitle;
        private TextBox txbTitle;
        private TextBox txbStartValue;
        private Label lblStartValue;
        private TextBox txbEndValue;
        private Label lblEndValue;
        private TextBox txbLifeYears;
        private Label lblLifeYears;
        private DateTimePicker dtpInInventory;
        private Label lblInInventory;
        private DateTimePicker dtpOutInventory;
        private Label lblOutInventory;
        private GroupBox groupBoxDepreciationType;
        private RadioButton rbDoubleDeclining;
        private RadioButton rbStraightLine;
        private Button btnAddItem;
        private Button btnRemoveItem;
        private Button btnCalculateTotal;
        private TextBox txbSummary;
    }
}
