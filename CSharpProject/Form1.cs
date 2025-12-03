namespace CSharpProject
{
    public partial class Form1 : Form
    {
        MYcontacts list;
        public Form1()
        {
            InitializeComponent();
            list = new Missions();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            grid();

        }

        private void grid()
        {
            dgContacts.AutoGenerateColumns = false;
            dgContacts.Columns[2].Visible = false;
            dgContacts.DataSource = list.ShowAll();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            grid();

        }

        private void btnNewcontact_Click(object sender, EventArgs e)
        {
            frmAddorEdit frm = new frmAddorEdit();
            frm.ShowDialog();
            if (frm.DialogResult == DialogResult.OK)
            {
                grid();
            }


        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            string name = dgContacts.CurrentRow.Cells[1].ToString();
            string family = dgContacts.CurrentRow.Cells[2].ToString();
            string fullname = name + " " + family;
            if (dgContacts.CurrentRow != null)
            {
                if (MessageBox.Show($"Are you sure that you want to delete {fullname} ?", "Are you sure ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int contactId = (int)dgContacts.CurrentRow.Cells[2].Value;
                    list.Delete(contactId);
                    grid();

                }
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            if (dgContacts.CurrentRow!=null)
            {
                int contactId = (int)dgContacts.CurrentRow.Cells[3].Value;
                frmAddorEdit frm = new frmAddorEdit();
                frm.contactID = contactId;
                if (frm.ShowDialog()==DialogResult.OK)
                {
                    grid();
                }
            }
        }
    }
}
