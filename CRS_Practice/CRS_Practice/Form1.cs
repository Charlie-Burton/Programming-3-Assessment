namespace CRS_Practice
{
    public partial class Form1 : Form
    {
        private List<Client> clients = new List<Client>();

        public Form1()
        {
            InitializeComponent();


            // Test clients used to check search and display
            clients.Add(new Client
            {
                ClientId = "C001",
                ClientName = "Meg Smith",
                ClientEmail = "megg@email.com",
                ClientPhone = "07700900001",
                ClientCategory = "Games",
                ClientAddress = "12 High Street, York"
            });
            clients.Add(new Client
            {
                ClientId = "C002",
                ClientName = "Armaan Khan",
                ClientEmail = "ak24@email.com",
                ClientPhone = "07700900002",
                ClientCategory = "Laptops & PC",
                ClientAddress = "12 peel Street, Middlesbrough"
            });
            clients.Add(new Client
            {
                ClientId = "C003",
                ClientName = "Rachel Hills",
                ClientEmail = "Rac@email.com",
                ClientPhone = "07700900003",
                ClientCategory = "Games",
                ClientAddress = "21 percy Street, Middlesbrough"
            });
            clients.Add(new Client
            {
                ClientId = "C004",
                ClientName = "Zara Khan",
                ClientEmail = "Zzz@email.com",
                ClientPhone = "07700900004",
                ClientCategory = "Office Tools",
                ClientAddress = "108 red car road, Thornaby"
            });
            clients.Add(new Client
            {
                ClientId = "C005",
                ClientName = "Zara Hills",
                ClientEmail = "zarHills@email.com",
                ClientPhone = "07700900005",
                ClientCategory = "Software",
                ClientAddress = "342 princess road, Middlesbrough"
            });
            clients.Add(new Client
            {
                ClientId = "C006",
                ClientName = "Sona Shres",
                ClientEmail = "SS@email.com",
                ClientPhone = "07700900006",
                ClientCategory = "Accessories",
                ClientAddress = "12 Aubrey Street, London"
            });
            clients.Add(new Client
            {
                ClientId = "C007",
                ClientName = "Bina No",
                ClientEmail = "NO@email.com",
                ClientPhone = "07700900007",
                ClientCategory = "Laptops & PC",
                ClientAddress = "72 Haviland road, Middlesbrough"
            });
            // Start with "Name" selected and show all clients
            cmbFilter.SelectedIndex = 0;
            btnShowAll_Click(this, EventArgs.Empty);

        }


        // Shows all clients, sorted by name or as stored
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            if (rbSorted.Checked)
            {
                dgvClients.DataSource = clients.OrderBy(c => c.ClientName).ToList();
            }
            else
            {
                dgvClients.DataSource = clients.ToList();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // Refreshes the table when "Sorted by name" is picked
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            btnShowAll_Click(sender, e);
        }

        // Refreshes the table when "As stored" is picked
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            btnShowAll_Click(sender, e);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        // Searches clients by the chosen filter and shows the matches
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (searchText == "")
            {
                MessageBox.Show("Please type something to search for.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string filter = cmbFilter.Text;
            List<Client> results;

            if (filter == "ID")
            {
                results = clients.Where(c => c.ClientId.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            else if (filter == "Category")
            {
                results = clients.Where(c => c.ClientCategory.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            else
            {
                results = clients.Where(c => c.ClientName.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            dgvClients.DataSource = results;
            if (results.Count == 0)
            {
                MessageBox.Show("No clients found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
