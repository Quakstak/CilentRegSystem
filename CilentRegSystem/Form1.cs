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

        private string GetCSVData()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string selectQuery = "SELECT * FROM Client";
                using (var command = new SqlCommand(selectQuery, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        StringBuilder csvBuilder = new StringBuilder();
                        // Write the header row
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            csvBuilder.Append(reader.GetName(i));
                            if (i < reader.FieldCount - 1)
                                csvBuilder.Append(",");
                        }
                        csvBuilder.AppendLine();
                        // Write the data rows
                        while (reader.Read())
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                csvBuilder.Append(reader[i].ToString());
                                if (i < reader.FieldCount - 1)
                                    csvBuilder.Append(",");
                            }
                            csvBuilder.AppendLine();
                        }
                        return csvBuilder.ToString();
                    }
                }
            }
        }

        private void ImportCSV(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
            {
                MessageBox.Show("File not found: " + filePath);
                return;
            }
            string csvData = System.IO.File.ReadAllText(filePath);
            ClearDatabase();
            GetDataFromCSV(csvData);
            LoadClients();
        }

        private void GetDataFromCSV(string csvData)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string[] lines = csvData.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 1; i < lines.Length; i++) // Start from 1 to skip header
                {
                    string[] values = lines[i].Split(',');
                    if (values.Length == 7)
                    {
                        var client = new Client(Convert.ToInt32(values[0]), values[1], values[2], values[3], values[4], values[5], values[6]);
                        if (Client.ClientExistsById(client.Id, connectionString))
                        {
                            Client.UpdateClient(client, connectionString);
                        }
                        else
                        {
                            Client.AddClient(client, connectionString);
                        }
                    }
                }
            }
        }

        private string CreateCSVFile(string csvData)
        {
            string filePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Clients.csv");
            System.IO.File.WriteAllText(filePath, csvData);
            return csvData;
        }

        private void ClearDatabase()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string deleteQuery = "DELETE FROM Client";
                using (var command = new SqlCommand(deleteQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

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

        private void importButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV files (*.csv)|*.csv|TXT files (*.txt)|*.txt|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                string fileType = System.IO.Path.GetExtension(filePath).ToLower();
                if (fileType == ".csv")
                {
                    ImportCSV(filePath);
                }
                else if (fileType == ".txt")
                {
                    // Implement logic to import TXT files if needed
                }
                else
                {
                    MessageBox.Show("Unsupported file type. Please select a CSV or TXT file.");
                }
            }
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            if (exportFileType.Text == "CSV")
            {
                string csvData = GetCSVData();
                FilePath.Text = csvData;
                CreateCSVFile(csvData);
            }
            else if (exportFileType.Text == "TXT")
            {

            }
            else
            {
                MessageBox.Show("Please select a valid file type.");
            }
        }
    }
}
