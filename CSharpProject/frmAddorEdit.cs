using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpProject
{
    public partial class frmAddorEdit : Form
    {
        MYcontacts repository;
        public int contactID = 0;
        public frmAddorEdit()
        {
            InitializeComponent();
            repository = new Missions();
        }

        private void frmAddorEdit_Load(object sender, EventArgs e)
        {
            if (contactID == 0)
            {
                this.Text = "Insert";

            }
            else
            {
                this.Text = "Edit";
                DataTable dt = repository.ShowColumn(contactID);
                txtname.Text = dt.Rows[0][0].ToString();
            }

        }

        bool validateInputs()
        {
            bool isValid = true;
            if (txtname.Text == "")
            {
                MessageBox.Show("Please enter Name", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtfamily.Text == "")
            {
                MessageBox.Show("Please enter Family", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtage.Value == 0)
            {
                MessageBox.Show("Please enter Age", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtphone.Text == "")
            {
                MessageBox.Show("Please enter Name", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return isValid;
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {

            if (validateInputs())
            {
                bool isSuccess = repository.Insert(txtname.Text, txtfamily.Text, Convert.ToInt32(txtage.Value), txtphone.Text, txtaddress.Text, txtemail.Text);
                if (isSuccess)
                {
                    MessageBox.Show("New contact was added successfully", "New contact", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Couldnt register the new contacct", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }

        }
    }
}
