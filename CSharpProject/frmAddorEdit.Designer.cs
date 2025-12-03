namespace CSharpProject
{
    partial class frmAddorEdit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtname = new TextBox();
            label2 = new Label();
            txtfamily = new TextBox();
            txtage = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            txtphone = new TextBox();
            label5 = new Label();
            txtemail = new TextBox();
            label6 = new Label();
            txtaddress = new TextBox();
            btnsubmit = new Button();
            ((System.ComponentModel.ISupportInitialize)txtage).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 0;
            label1.Text = "Name :";
            // 
            // txtname
            // 
            txtname.Location = new Point(63, 6);
            txtname.Name = "txtname";
            txtname.Size = new Size(100, 23);
            txtname.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(188, 9);
            label2.Name = "label2";
            label2.Size = new Size(48, 15);
            label2.TabIndex = 2;
            label2.Text = "Family :";
            // 
            // txtfamily
            // 
            txtfamily.BackColor = SystemColors.Window;
            txtfamily.Location = new Point(242, 6);
            txtfamily.Name = "txtfamily";
            txtfamily.Size = new Size(172, 23);
            txtfamily.TabIndex = 3;
            // 
            // txtage
            // 
            txtage.Location = new Point(63, 35);
            txtage.Name = "txtage";
            txtage.Size = new Size(100, 23);
            txtage.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 37);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 5;
            label3.Text = "Age :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(188, 37);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 6;
            label4.Text = "Phone :";
            // 
            // txtphone
            // 
            txtphone.Location = new Point(242, 35);
            txtphone.Name = "txtphone";
            txtphone.Size = new Size(172, 23);
            txtphone.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 92);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 8;
            label5.Text = "Email :";
            // 
            // txtemail
            // 
            txtemail.Location = new Point(60, 89);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(354, 23);
            txtemail.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(-1, 143);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 10;
            label6.Text = "Address :";
            // 
            // txtaddress
            // 
            txtaddress.Location = new Point(73, 143);
            txtaddress.Multiline = true;
            txtaddress.Name = "txtaddress";
            txtaddress.Size = new Size(341, 100);
            txtaddress.TabIndex = 11;
            // 
            // btnsubmit
            // 
            btnsubmit.Location = new Point(12, 269);
            btnsubmit.Name = "btnsubmit";
            btnsubmit.Size = new Size(75, 23);
            btnsubmit.TabIndex = 12;
            btnsubmit.Text = "Submit";
            btnsubmit.UseVisualStyleBackColor = true;
            btnsubmit.Click += btnsubmit_Click;
            // 
            // frmAddorEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 304);
            Controls.Add(btnsubmit);
            Controls.Add(txtaddress);
            Controls.Add(label6);
            Controls.Add(txtemail);
            Controls.Add(label5);
            Controls.Add(txtphone);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtage);
            Controls.Add(txtfamily);
            Controls.Add(label2);
            Controls.Add(txtname);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmAddorEdit";
            StartPosition = FormStartPosition.CenterParent;
            Load += frmAddorEdit_Load;
            ((System.ComponentModel.ISupportInitialize)txtage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtname;
        private Label label2;
        private TextBox txtfamily;
        private NumericUpDown txtage;
        private Label label3;
        private Label label4;
        private TextBox txtphone;
        private Label label5;
        private TextBox txtemail;
        private Label label6;
        private TextBox txtaddress;
        private Button btnsubmit;
    }
}