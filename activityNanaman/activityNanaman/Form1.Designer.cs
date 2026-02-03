namespace activityNanaman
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
            panel1 = new Panel();
            rdoOverload = new RadioButton();
            rdoItalian = new RadioButton();
            rdoHawaiian = new RadioButton();
            label1 = new Label();
            panel2 = new Panel();
            cbBellPepper = new CheckBox();
            cbPepperoni = new CheckBox();
            cbBacon = new CheckBox();
            cbCheese = new CheckBox();
            label2 = new Label();
            panel3 = new Panel();
            rdoLarge = new RadioButton();
            rdoMedium = new RadioButton();
            rdoSmall = new RadioButton();
            label3 = new Label();
            groupBox1 = new GroupBox();
            btnPay = new Button();
            txtChange = new TextBox();
            txtAmountPaid = new TextBox();
            txtTotalAmount = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            btnStart = new Button();
            btnCompute = new Button();
            btnEnd = new Button();
            panel4 = new Panel();
            label8 = new Label();
            label7 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            groupBox1.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(rdoOverload);
            panel1.Controls.Add(rdoItalian);
            panel1.Controls.Add(rdoHawaiian);
            panel1.Controls.Add(label1);
            panel1.Enabled = false;
            panel1.Location = new Point(12, 22);
            panel1.Name = "panel1";
            panel1.Size = new Size(467, 111);
            panel1.TabIndex = 0;
            // 
            // rdoOverload
            // 
            rdoOverload.AutoSize = true;
            rdoOverload.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdoOverload.Location = new Point(350, 56);
            rdoOverload.Name = "rdoOverload";
            rdoOverload.Size = new Size(76, 19);
            rdoOverload.TabIndex = 11;
            rdoOverload.TabStop = true;
            rdoOverload.Text = "Overload";
            rdoOverload.UseVisualStyleBackColor = true;
            // 
            // rdoItalian
            // 
            rdoItalian.AutoSize = true;
            rdoItalian.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdoItalian.Location = new Point(192, 56);
            rdoItalian.Name = "rdoItalian";
            rdoItalian.Size = new Size(59, 19);
            rdoItalian.TabIndex = 10;
            rdoItalian.TabStop = true;
            rdoItalian.Text = "Italian";
            rdoItalian.UseVisualStyleBackColor = true;
            // 
            // rdoHawaiian
            // 
            rdoHawaiian.AutoSize = true;
            rdoHawaiian.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdoHawaiian.Location = new Point(21, 56);
            rdoHawaiian.Name = "rdoHawaiian";
            rdoHawaiian.Size = new Size(75, 19);
            rdoHawaiian.TabIndex = 9;
            rdoHawaiian.TabStop = true;
            rdoHawaiian.Text = "Hawaiian";
            rdoHawaiian.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(11, 10);
            label1.Name = "label1";
            label1.Size = new Size(50, 21);
            label1.TabIndex = 8;
            label1.Text = "Type:";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.Controls.Add(cbBellPepper);
            panel2.Controls.Add(cbPepperoni);
            panel2.Controls.Add(cbBacon);
            panel2.Controls.Add(cbCheese);
            panel2.Controls.Add(label2);
            panel2.Enabled = false;
            panel2.Location = new Point(12, 143);
            panel2.Name = "panel2";
            panel2.Size = new Size(279, 111);
            panel2.TabIndex = 1;
            // 
            // cbBellPepper
            // 
            cbBellPepper.AutoSize = true;
            cbBellPepper.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cbBellPepper.Location = new Point(140, 71);
            cbBellPepper.Name = "cbBellPepper";
            cbBellPepper.Size = new Size(90, 19);
            cbBellPepper.TabIndex = 13;
            cbBellPepper.Text = "Bell Pepper";
            cbBellPepper.UseVisualStyleBackColor = true;
            // 
            // cbPepperoni
            // 
            cbPepperoni.AutoSize = true;
            cbPepperoni.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cbPepperoni.Location = new Point(140, 46);
            cbPepperoni.Name = "cbPepperoni";
            cbPepperoni.Size = new Size(83, 19);
            cbPepperoni.TabIndex = 12;
            cbPepperoni.Text = "Pepperoni";
            cbPepperoni.UseVisualStyleBackColor = true;
            // 
            // cbBacon
            // 
            cbBacon.AutoSize = true;
            cbBacon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cbBacon.Location = new Point(21, 71);
            cbBacon.Name = "cbBacon";
            cbBacon.Size = new Size(60, 19);
            cbBacon.TabIndex = 11;
            cbBacon.Text = "Bacon";
            cbBacon.UseVisualStyleBackColor = true;
            // 
            // cbCheese
            // 
            cbCheese.AutoSize = true;
            cbCheese.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cbCheese.Location = new Point(21, 46);
            cbCheese.Name = "cbCheese";
            cbCheese.Size = new Size(66, 19);
            cbCheese.TabIndex = 10;
            cbCheese.Text = "Cheese";
            cbCheese.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(11, 10);
            label2.Name = "label2";
            label2.Size = new Size(143, 21);
            label2.TabIndex = 9;
            label2.Text = "Add on Toppings:";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ActiveCaption;
            panel3.Controls.Add(rdoLarge);
            panel3.Controls.Add(rdoMedium);
            panel3.Controls.Add(rdoSmall);
            panel3.Controls.Add(label3);
            panel3.Enabled = false;
            panel3.Location = new Point(297, 143);
            panel3.Name = "panel3";
            panel3.Size = new Size(182, 111);
            panel3.TabIndex = 2;
            // 
            // rdoLarge
            // 
            rdoLarge.AutoSize = true;
            rdoLarge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdoLarge.Location = new Point(14, 84);
            rdoLarge.Name = "rdoLarge";
            rdoLarge.Size = new Size(56, 19);
            rdoLarge.TabIndex = 14;
            rdoLarge.TabStop = true;
            rdoLarge.Text = "Large";
            rdoLarge.UseVisualStyleBackColor = true;
            // 
            // rdoMedium
            // 
            rdoMedium.AutoSize = true;
            rdoMedium.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdoMedium.Location = new Point(14, 59);
            rdoMedium.Name = "rdoMedium";
            rdoMedium.Size = new Size(71, 19);
            rdoMedium.TabIndex = 13;
            rdoMedium.TabStop = true;
            rdoMedium.Text = "Medium";
            rdoMedium.UseVisualStyleBackColor = true;
            // 
            // rdoSmall
            // 
            rdoSmall.AutoSize = true;
            rdoSmall.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdoSmall.Location = new Point(14, 34);
            rdoSmall.Name = "rdoSmall";
            rdoSmall.Size = new Size(55, 19);
            rdoSmall.TabIndex = 12;
            rdoSmall.TabStop = true;
            rdoSmall.Text = "Small";
            rdoSmall.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(14, 10);
            label3.Name = "label3";
            label3.Size = new Size(45, 21);
            label3.TabIndex = 10;
            label3.Text = "Size:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveCaption;
            groupBox1.Controls.Add(btnPay);
            groupBox1.Controls.Add(txtChange);
            groupBox1.Controls.Add(txtAmountPaid);
            groupBox1.Controls.Add(txtTotalAmount);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Enabled = false;
            groupBox1.Location = new Point(12, 260);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(467, 155);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Payment Information";
            // 
            // btnPay
            // 
            btnPay.BackColor = SystemColors.GradientActiveCaption;
            btnPay.FlatStyle = FlatStyle.Popup;
            btnPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPay.ForeColor = SystemColors.WindowText;
            btnPay.Location = new Point(348, 103);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(86, 27);
            btnPay.TabIndex = 8;
            btnPay.Text = "Pay";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // txtChange
            // 
            txtChange.Font = new Font("Segoe UI", 11F);
            txtChange.Location = new Point(163, 103);
            txtChange.Name = "txtChange";
            txtChange.Size = new Size(181, 27);
            txtChange.TabIndex = 17;
            // 
            // txtAmountPaid
            // 
            txtAmountPaid.Font = new Font("Segoe UI", 11F);
            txtAmountPaid.Location = new Point(163, 72);
            txtAmountPaid.Name = "txtAmountPaid";
            txtAmountPaid.Size = new Size(267, 27);
            txtAmountPaid.TabIndex = 16;
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.Font = new Font("Segoe UI", 11F);
            txtTotalAmount.Location = new Point(163, 39);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.Size = new Size(267, 27);
            txtTotalAmount.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.Location = new Point(31, 106);
            label6.Name = "label6";
            label6.Size = new Size(65, 20);
            label6.TabIndex = 14;
            label6.Text = "Change:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.Location = new Point(31, 75);
            label5.Name = "label5";
            label5.Size = new Size(105, 20);
            label5.TabIndex = 13;
            label5.Text = "Amount Paid:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.Location = new Point(31, 42);
            label4.Name = "label4";
            label4.Size = new Size(101, 20);
            label4.TabIndex = 12;
            label4.Text = "Total Amont:";
            // 
            // btnStart
            // 
            btnStart.BackColor = SystemColors.GradientActiveCaption;
            btnStart.FlatStyle = FlatStyle.Popup;
            btnStart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStart.Location = new Point(23, 432);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(139, 39);
            btnStart.TabIndex = 4;
            btnStart.Text = "Start Transaction";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnCompute
            // 
            btnCompute.BackColor = SystemColors.GradientActiveCaption;
            btnCompute.FlatStyle = FlatStyle.Popup;
            btnCompute.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCompute.Location = new Point(175, 432);
            btnCompute.Name = "btnCompute";
            btnCompute.Size = new Size(139, 39);
            btnCompute.TabIndex = 5;
            btnCompute.Text = "Compute";
            btnCompute.UseVisualStyleBackColor = false;
            btnCompute.Click += btnCompute_Click;
            // 
            // btnEnd
            // 
            btnEnd.BackColor = SystemColors.GradientActiveCaption;
            btnEnd.FlatStyle = FlatStyle.Popup;
            btnEnd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEnd.Location = new Point(325, 432);
            btnEnd.Name = "btnEnd";
            btnEnd.Size = new Size(139, 39);
            btnEnd.TabIndex = 6;
            btnEnd.Text = "End Transaction";
            btnEnd.UseVisualStyleBackColor = false;
            btnEnd.Visible = false;
            btnEnd.Click += btnEnd_Click;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ActiveCaption;
            panel4.Controls.Add(label8);
            panel4.Location = new Point(-4, 498);
            panel4.Name = "panel4";
            panel4.Size = new Size(497, 45);
            panel4.TabIndex = 7;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.Location = new Point(255, 14);
            label8.Name = "label8";
            label8.Size = new Size(228, 19);
            label8.TabIndex = 9;
            label8.Text = "Developed by: Genese, Shawn G.";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(12, 4);
            label7.Name = "label7";
            label7.Size = new Size(166, 15);
            label7.TabIndex = 8;
            label7.Text = "Pizza House - Shawn Genese";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(491, 541);
            Controls.Add(label7);
            Controls.Add(panel4);
            Controls.Add(btnEnd);
            Controls.Add(btnCompute);
            Controls.Add(btnStart);
            Controls.Add(groupBox1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private GroupBox groupBox1;
        private Button btnStart;
        private Button btnCompute;
        private Button btnEnd;
        private RadioButton rdoOverload;
        private RadioButton rdoItalian;
        private RadioButton rdoHawaiian;
        private Label label1;
        private CheckBox cbBellPepper;
        private CheckBox cbPepperoni;
        private CheckBox cbBacon;
        private CheckBox cbCheese;
        private Label label2;
        private RadioButton rdoLarge;
        private RadioButton rdoMedium;
        private RadioButton rdoSmall;
        private Label label3;
        private TextBox txtChange;
        private TextBox txtAmountPaid;
        private TextBox txtTotalAmount;
        private Label label6;
        private Label label5;
        private Label label4;
        private Panel panel4;
        private Button btnPay;
        private Label label8;
        private Label label7;
    }
}
