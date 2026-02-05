using System;

namespace Phone_book
{
    public partial class Form1 : Form
    {
        Dictionary<string, Person> contacts = new Dictionary<string, Person>();
        public Form1()
        {
            InitializeComponent();


            var p1 = new Person { FirstName = "Miguel", LastName = "Doe", MobilePhone = "4830984750", WorkPhone = "4830984750", Address = "123 Aplha Ln, AL" };
            var p2 = new Person { FirstName = "Kimberly", LastName = "Doe", MobilePhone = "9874659374", WorkPhone = "4830784750", Address = "321 Ahlpa Ln, NC" };
            var p3 = new Person { FirstName = "Meatball", LastName = "Doe", MobilePhone = "3526453627", WorkPhone = "4830584750", Address = "67 Tounge Ln, VA" };
            var p4 = new Person { FirstName = "Sauce", LastName = "Doe", MobilePhone = "4536758543", WorkPhone = "4830964750", Address = "86 TungTung Ln, WV" };
            contacts.Add(BuildKey(p1), p1);
            contacts.Add(BuildKey(p2), p2);
            contacts.Add(BuildKey(p3), p3);
            contacts.Add(BuildKey(p4), p4);
            RefreshGrid();
        }

        private string BuildKey(Person p) => $"{p.FirstName} {p.LastName}".Trim().ToLower();


        private void RefreshGrid()
        {
            dgvContacts.DataSource = null;
            dgvContacts.DataSource = contacts.Values.ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var f = new AddContact())
            {
                if (f.ShowDialog() == DialogResult.OK && f.NewPerson != null)
                {
                    var p = f.NewPerson;
                    string key = BuildKey(p);

                    if (contacts.ContainsKey(key))
                    {
                        MessageBox.Show("That contact already exists.");
                        return;
                    }

                    contacts.Add(key, p);
                    RefreshGrid();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            {
                if (dgvContacts.CurrentRow == null)
                {
                    MessageBox.Show("No Contact selected");
                }
                else
                {
                    Person selectedcontact = (Person)dgvContacts.CurrentRow.DataBoundItem;
                    string key = BuildKey(selectedcontact);
                    contacts.Remove(key);
                    RefreshGrid();
                }

            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(search))
            {
                MessageBox.Show("You must enter a name to search");
                return;
            }
            else if (contacts.TryGetValue(search,out Person found))
            {
                MessageBox.Show($"Name: {found.FirstName} {found.LastName}/n" + $"Mobile: {found.MobilePhone}\n" + $"Work: {found.WorkPhone}\n" + $"Address: {found.Address}\n" + "Contact Found");
            }
            else
            {
                MessageBox.Show("Contact Not Found");
            }
        }
    }
}