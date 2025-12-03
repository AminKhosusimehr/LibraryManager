namespace CSharpProject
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dgContacts = new DataGridView();
            asm = new DataGridViewTextBoxColumn();
            Family = new DataGridViewTextBoxColumn();
            ContactId = new DataGridViewTextBoxColumn();
            Age = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            PhoneNumber = new DataGridViewTextBoxColumn();
            toolStrip1 = new ToolStrip();
            btnNewcontact = new ToolStripButton();
            btnRefresh = new ToolStripButton();
            Search = new GroupBox();
            btndelete = new Button();
            btnedit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgContacts).BeginInit();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgContacts
            // 
            dgContacts.AllowUserToAddRows = false;
            dgContacts.AllowUserToDeleteRows = false;
            dgContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgContacts.Columns.AddRange(new DataGridViewColumn[] { asm, Family, ContactId, Age, Address, PhoneNumber });
            dgContacts.Location = new Point(2, 175);
            dgContacts.Name = "dgContacts";
            dgContacts.ReadOnly = true;
            dgContacts.Size = new Size(782, 222);
            dgContacts.TabIndex = 0;
            // 
            // asm
            // 
            asm.DataPropertyName = "Name";
            asm.HeaderText = "asm";
            asm.Name = "asm";
            asm.ReadOnly = true;
            // 
            // Family
            // 
            Family.DataPropertyName = "Family";
            Family.HeaderText = "FamilyName";
            Family.Name = "Family";
            Family.ReadOnly = true;
            // 
            // ContactId
            // 
            ContactId.DataPropertyName = "ContactID";
            ContactId.HeaderText = "ContactID";
            ContactId.Name = "ContactId";
            ContactId.ReadOnly = true;
            // 
            // Age
            // 
            Age.DataPropertyName = "Age";
            Age.HeaderText = "Age";
            Age.Name = "Age";
            Age.ReadOnly = true;
            // 
            // Address
            // 
            Address.DataPropertyName = "Address";
            Address.HeaderText = "Address";
            Address.Name = "Address";
            Address.ReadOnly = true;
            // 
            // PhoneNumber
            // 
            PhoneNumber.DataPropertyName = "Phone";
            PhoneNumber.HeaderText = "Phone Number";
            PhoneNumber.Name = "PhoneNumber";
            PhoneNumber.ReadOnly = true;
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnNewcontact, btnRefresh });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(784, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnNewcontact
            // 
            btnNewcontact.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnNewcontact.Image = (Image)resources.GetObject("btnNewcontact.Image");
            btnNewcontact.ImageTransparentColor = Color.Magenta;
            btnNewcontact.Name = "btnNewcontact";
            btnNewcontact.Size = new Size(105, 22);
            btnNewcontact.Text = "Add New Contact";
            btnNewcontact.Click += btnNewcontact_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnRefresh.Image = (Image)resources.GetObject("btnRefresh.Image");
            btnRefresh.ImageTransparentColor = Color.Magenta;
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(50, 22);
            btnRefresh.Text = "Refresh";
            btnRefresh.Click += btnRefresh_Click;
            // 
            // Search
            // 
            Search.Location = new Point(0, 53);
            Search.Name = "Search";
            Search.Size = new Size(784, 116);
            Search.TabIndex = 2;
            Search.TabStop = false;
            Search.Text = "Search";
            // 
            // btndelete
            // 
            btndelete.Location = new Point(83, 437);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(75, 23);
            btndelete.TabIndex = 3;
            btndelete.Text = "Delete";
            btndelete.UseVisualStyleBackColor = true;
            btndelete.Click += btndelete_Click;
            // 
            // btnedit
            // 
            btnedit.Location = new Point(2, 437);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(75, 23);
            btnedit.TabIndex = 4;
            btnedit.Text = "Edit";
            btnedit.UseVisualStyleBackColor = true;
            btnedit.Click += btnedit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 561);
            Controls.Add(btnedit);
            Controls.Add(btndelete);
            Controls.Add(Search);
            Controls.Add(toolStrip1);
            Controls.Add(dgContacts);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgContacts).EndInit();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgContacts;
        private ToolStrip toolStrip1;
        private GroupBox Search;
        private DataGridViewTextBoxColumn asm;
        private DataGridViewTextBoxColumn Family;
        private DataGridViewTextBoxColumn ContactId;
        private DataGridViewTextBoxColumn Age;
        private DataGridViewTextBoxColumn Address;
        private DataGridViewTextBoxColumn PhoneNumber;
        private ToolStripButton btnNewcontact;
        private ToolStripButton btnRefresh;
        private Button btndelete;
        private Button btnedit;
    }
}
