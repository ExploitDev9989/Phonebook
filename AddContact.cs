using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Phone_book
{

    public partial class AddContact : Form
    {
        public AddContact()
        {
            InitializeComponent();
        }

        private void AddContact_Load(object sender, EventArgs e)
        {

        }
        public Person NewPerson
        {
            get; private set;
        }

        private void btnSub_Click(object sender, EventArgs e)
        {

            NewPerson = new Person
            {
                FirstName = txtFName.Text.Trim(),
                LastName = txtLName.Text.Trim(),
                MobilePhone = txtMobile.Text.Trim(),
                WorkPhone = txtWork.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };


            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

