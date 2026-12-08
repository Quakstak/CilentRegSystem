using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;
using System.Security.Policy;

namespace CilentRegSystem
{
    public partial class Form1 : Form
    {
        private readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Clients.mdf") + ";Integrated Security = True";

        BindingSource clientsBindingSource = new BindingSource();

        public Client client;
        public Form1()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            var clients = Client.LoadAllClients(connectionString);
            clientsBindingSource.DataSource = clients;
            ClientDataDisplay.DataSource = clientsBindingSource;
        }



        private void clientBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.clientsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.clientsDataSet);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'clientsDataSet.Client' table. You can move, or remove it, as needed.
            this.clientTableAdapter.Fill(this.clientsDataSet.Client);
            FilePath.Text = connectionString;

        }

        private void clrBtn_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {

        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            bool clientExists = Client.ClientExists(fNameTBox.Text, lNameTBox.Text, addressTBox.Text, pNumTBox.Text, emailTBox.Text, connectionString);

            if (clientExists)
            {
                DialogResult result = MessageBox.Show("A client with the same details already exists. Would you like to edit the existing client?", "Client Exists", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (result == DialogResult.OK)
                {
                    // Edit the existing client
                    EditClient();
                }
                return;
            }
            else
            {
                var client = new Client(0, fNameTBox.Text, lNameTBox.Text, addressTBox.Text, pNumTBox.Text, emailTBox.Text);
                Client.AddClient(client, connectionString);
                LoadClients();
            }

            
        }

        private void EditClient()
        {
            
        }
    }
}
