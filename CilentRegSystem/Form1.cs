using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            FilePath.Text = connectionString;
            var clients = Client.LoadAllClients(connectionString);
            clientsBindingSource.DataSource = clients;
            ClientDataDisplay.DataSource = clientsBindingSource;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'clientsDataSet.Client' table. You can move, or remove it, as needed.
            
            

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

            if (string.IsNullOrWhiteSpace(fNameTBox.Text) || string.IsNullOrWhiteSpace(lNameTBox.Text) || string.IsNullOrWhiteSpace(addressTBox.Text) || string.IsNullOrWhiteSpace(pNumTBox.Text) || string.IsNullOrWhiteSpace(emailTBox.Text) || string.IsNullOrWhiteSpace(pCategoryComboBox.Text))
            {
                MessageBox.Show("Please fill in all fields before adding a client.");
                return;
            }

            if (clientExists)
            {
                DialogResult result = MessageBox.Show("A client with the same details already exists. Would you like to edit an existing client?", "Client Exists", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (result == DialogResult.OK)
                {
                    // Edit the existing client
                    EditClient();
                }
                return;
            }
            else
            {
                var client = new Client(0, fNameTBox.Text, lNameTBox.Text, addressTBox.Text, pNumTBox.Text, emailTBox.Text, pCategoryComboBox.Text);
                Client.AddClient(client, connectionString);
                LoadClients();
            }

            
        }

        private void EditClient()
        { 
            addGroupBox.Visible = false;
            editGroupBox.Visible = true;
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {

        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            EditClient();
        }

        private void closeEditBtn_Click(object sender, EventArgs e)
        {
            addGroupBox.Visible = true;
            editGroupBox.Visible = false;
            fNameTBox.Text = string.Empty;
            lNameTBox.Text = string.Empty;
            addressTBox.Text = string.Empty;
            pNumTBox.Text = string.Empty;
            emailTBox.Text = string.Empty;
        }

        private void editEditButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(fNameEditTBox.Text) || string.IsNullOrWhiteSpace(lNameEditTBox.Text) || string.IsNullOrWhiteSpace(addressEditTBox.Text) || string.IsNullOrWhiteSpace(pNumEditTBox.Text) || string.IsNullOrWhiteSpace(emailEditTBox.Text) || string.IsNullOrWhiteSpace(pCategoryEditComboBox.Text))
            {
                MessageBox.Show("Please fill in all fields before updating the client.");
                return;
            }

            bool clientExistsByID = Client.ClientExistsById(Convert.ToInt32(idEditTBox.Text), connectionString);


            if (Client.ClientExists(fNameEditTBox.Text, lNameEditTBox.Text, addressEditTBox.Text, pNumEditTBox.Text, emailEditTBox.Text, connectionString))
            {
                MessageBox.Show("A client with the same details already exists. Please check the details and try again.", "Client Exists");
                return;
            }

            if (clientExistsByID)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to edit client "+ idEditTBox.Text + "?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (result == DialogResult.OK)
                {
                    var newClient = new Client(Convert.ToInt32(idEditTBox.Text), fNameEditTBox.Text, lNameEditTBox.Text, addressEditTBox.Text, pNumEditTBox.Text, emailEditTBox.Text, pCategoryEditComboBox.Text);
                    Client.UpdateClient(newClient, connectionString);
                    LoadClients();
                }
                else
                {
                    idEditTBox.Text = string.Empty;
                    fNameEditTBox.Text = string.Empty;
                    lNameEditTBox.Text = string.Empty;
                    addressEditTBox.Text = string.Empty;
                    pNumEditTBox.Text = string.Empty;
                    emailEditTBox.Text = string.Empty;
                }
            
            }
            else
            {
                MessageBox.Show("Client id not found. Please check the details and try again.", "Client Not Found");
            }
        }

        private void editGroupBox_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
