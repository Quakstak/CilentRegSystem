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
using System.Security.Cryptography;

namespace CilentRegSystem
{
    public partial class Form1 : Form
    {
        // Defines the connection string to the database file, uses GetEntryAssembly to fidn the file path no matter where the program is stored
        private readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Clients.mdf") + ";Integrated Security = True";

        // Creates a BindingSource that will allow me to connect the database to the GUI
        BindingSource clientsBindingSource = new BindingSource();

        public Client client;
        public Form1()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            // Debug line that shows the connection string in the GUI to make sure the string is correctly formed
            FilePath.Text = connectionString;
            // Loads the current database information
            var clients = Client.LoadAllClients(connectionString);
            // Sets the BindingSource's DataSource to the list of clients
            clientsBindingSource.DataSource = clients;
            // Connects the GUI table to the BindingSource
            ClientDataDisplay.DataSource = clientsBindingSource;
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            // Checks if Client information already exists
            bool clientExists = Client.ClientExists(fNameTBox.Text, lNameTBox.Text, addressTBox.Text, pNumTBox.Text, emailTBox.Text, connectionString);
            // Checks if any of the input fields are empty as the database does not allow for null values
            if (string.IsNullOrWhiteSpace(fNameTBox.Text) || string.IsNullOrWhiteSpace(lNameTBox.Text) || string.IsNullOrWhiteSpace(addressTBox.Text) || string.IsNullOrWhiteSpace(pNumTBox.Text) || string.IsNullOrWhiteSpace(emailTBox.Text) || string.IsNullOrWhiteSpace(pCategoryComboBox.Text))
            {   
                // Displays an error and returns
                MessageBox.Show("Please fill in all fields before adding a client.");
                return;
            }

            // If client exists already, prompt the user to edit an existing client instead of adding a new one
            if (clientExists)
            {
                DialogResult result = MessageBox.Show("A client with the same details already exists. Would you like to edit an existing client?", "Client Exists", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (result == DialogResult.OK) { EditClient(); }
                return;
            }
            else
            {
                // Builds the client using the innfomation in the input fields and adds it to the database
                var client = new Client(0, fNameTBox.Text, lNameTBox.Text, addressTBox.Text, pNumTBox.Text, emailTBox.Text, pCategoryComboBox.Text);
                Client.AddClient(client, connectionString);
                // Clears the input fields after a client is added
                ClearInputFields();
                // Reloads the GUI table to reflect the updated information
                LoadClients();
            }
        }

        private void EditClient()
        {
            // Switches the GUI to edit mode by disabling the add group box and enabling the edit group box 
            addGroupBox.Visible = false;
            editGroupBox.Visible = true;
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            // Function added for Delete button
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            //Switches to edit mode with a button click
            EditClient();
        }

        private void closeEditBtn_Click(object sender, EventArgs e)
        {
            // Switches back to add mode with a button click, also clears
            addGroupBox.Visible = true;
            editGroupBox.Visible = false;
            // Clears the input fields after switching back to add mode
            ClearInputFields();
        }

        // Clears all input fields in the GUI
        private void ClearInputFields() 
        {
            fNameTBox.Text = string.Empty;
            lNameTBox.Text = string.Empty;
            addressTBox.Text = string.Empty;
            pNumTBox.Text = string.Empty;
            emailTBox.Text = string.Empty;
            idEditTBox.Text = string.Empty;
            fNameEditTBox.Text = string.Empty;
            lNameEditTBox.Text = string.Empty;
            addressEditTBox.Text = string.Empty;
            pNumEditTBox.Text = string.Empty;
            emailEditTBox.Text = string.Empty;
        }

        private void editEditButton_Click(object sender, EventArgs e)
        {
            // Checks if any of the input fields are empty as the database does not allow for null values
            if (string.IsNullOrWhiteSpace(fNameEditTBox.Text) || string.IsNullOrWhiteSpace(lNameEditTBox.Text) || string.IsNullOrWhiteSpace(addressEditTBox.Text) || string.IsNullOrWhiteSpace(pNumEditTBox.Text) || string.IsNullOrWhiteSpace(emailEditTBox.Text) || string.IsNullOrWhiteSpace(pCategoryEditComboBox.Text))
            {
                MessageBox.Show("Please fill in all fields before updating the client.");
                return;
            }

            // Makes sure a client with the inputted ID exixts before attempting to change its information
            bool clientExistsByID = Client.ClientExistsById(Convert.ToInt32(idEditTBox.Text), connectionString);
            // Checks if a client exists with the same NEW information to avoid editing an entry to be identical to another
            if (Client.ClientExists(fNameEditTBox.Text, lNameEditTBox.Text, addressEditTBox.Text, pNumEditTBox.Text, emailEditTBox.Text, connectionString))
            {
                MessageBox.Show("A client with the same details already exists. Please check the details and try again.", "Client Exists");
                return;
            }

            if (clientExistsByID)
            {
                // Displays confirmation dialog to make sure the user wants to edit the client
                DialogResult result = MessageBox.Show("Are you sure you want to edit client "+ idEditTBox.Text + "?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (result == DialogResult.OK)
                {
                    // Builds the new client using the input fields
                    var newClient = new Client(Convert.ToInt32(idEditTBox.Text), fNameEditTBox.Text, lNameEditTBox.Text, addressEditTBox.Text, pNumEditTBox.Text, emailEditTBox.Text, pCategoryEditComboBox.Text);
                    // Updates the client with the new information
                    Client.UpdateClient(newClient, connectionString);
                    // Reloads the GUI table to reflect the updated information
                    LoadClients();
                }
                else
                {
                    // If the user cancels the edit, clears the input fields
                    ClearInputFields();
                }
            
            }
            // If the client ID does not exist, displays an error message
            else
            {
                MessageBox.Show("Client id not found. Please check the details and try again.", "Client Not Found");
            }
        }

        // Clears the entire database of all clients, only used for testing and importing data
        private void ClearDatabase()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Deletes all records from the Client table
                string deleteQuery = "DELETE FROM Client";
                using (var command = new SqlCommand(deleteQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        // Import and Export Functions
        private void importButton_Click(object sender, EventArgs e)
        {
            // Opens a file selection menu to allow the user to select a file to import
            OpenFileDialog openFileDialog = new OpenFileDialog();
            // The filter makes the menu only show CSV and TXT files as options for import
            openFileDialog.Filter = "CSV files (*.csv); TXT files (*.txt)|*.csv; *.txt";
            // Checks user selected a file
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Stores the file path and gets the extension of the file to detirmine its type
                string filePath = openFileDialog.FileName;
                string fileType = System.IO.Path.GetExtension(filePath).ToLower();
                // Checks the file type is an acceptable type and calls the import function
                if (fileType == ".csv" || fileType == ".txt")
                {
                    ImportFile(filePath);
                }
                // Displays an error if the file type is unsupported
                else
                {
                    MessageBox.Show("Unsupported file type. Please select a CSV or TXT file.");
                }
            }
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            // Checks a file type is selected in the GUI
            if (exportFileType.Text == "CSV" || exportFileType.Text == "TXT")
            {
                // Calls the function to create the string data to be exported
                string csvData = MakeFileData();
                // Displays the data in the GUI for debugging purposes, will be removed
                FilePath.Text = csvData;
                // Calls the function to create the file with the data and the selected file type
                CreateFile(csvData, exportFileType.Text);
            }
            // Displays an error if no file type is selected
            else
            {
                MessageBox.Show("Please select a valid file type.");
            }
        }

        // Function to create the string data to be exported
        private string MakeFileData()
        {
            // Connects to the database and retrieves all client data
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string selectQuery = "SELECT * FROM Client";
                using (var command = new SqlCommand(selectQuery, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        // Creates a StringBuilder to build the CSV data
                        StringBuilder csvBuilder = new StringBuilder();
                        // Write the header row by getting the column names from the reader
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            csvBuilder.Append(reader.GetName(i));
                            if (i < reader.FieldCount - 1)
                                csvBuilder.Append(",");
                        }
                        csvBuilder.AppendLine();
                        // Write the data rows by reading each row from the reader and appending it to the StringBuilder seperated by a comma for CSV formatting
                        while (reader.Read())
                        {
                            // Loops through each column in the table
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                csvBuilder.Append(reader[i].ToString());
                                if (i < reader.FieldCount - 1)
                                    csvBuilder.Append(",");
                            }
                            csvBuilder.AppendLine();
                        }
                        // Runs the data through the encryption function before returning the string to be written
                        csvBuilder = new StringBuilder(EncryptData(csvBuilder.ToString()));
                        return csvBuilder.ToString();
                    }
                }
            }
        }

        private string EncryptData(string data)
        {
            // Uses AES encryption to encrypt the data
            using (Aes aes = Aes.Create())
            {
                // Sets the key and IV for AES encryption, which i got and edited from https://randomkeygen.com
                aes.Key = Encoding.UTF8.GetBytes("cf2caacf9ce3a71cfeca469ac4be2fa8"); 
                aes.IV = Encoding.UTF8.GetBytes("e4d0b78eb4aa6048");
                // Creates an encryptor to perform the transformation
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                // Opens a memory stream to hold the encrypted data during encryption
                using (var memStream = new System.IO.MemoryStream())
                {
                    // Uses the in built CryptoStream class to perform and write the encrypted data
                    using (var cryptoStream = new CryptoStream(memStream, encryptor, CryptoStreamMode.Write))
                    // Uses a StreamWriter to write the data to the CryptoStream
                    using (var streamWriter = new System.IO.StreamWriter(cryptoStream))
                    {
                        streamWriter.Write(data);
                    }
                    // Converts the encrypted data in the memory stream to a Base64 string for easy storage and returns it
                    return Convert.ToBase64String(memStream.ToArray());
                }
            }
        }

        private string DecryptData(string encryptedData)
        {
            // Follows mostly the same process to decrypt the data but uses the streamReader to read the data instead of writing it
            using (Aes aes = Aes.Create())
            {
                // Uses the same keys to decrypt the data
                aes.Key = Encoding.UTF8.GetBytes("cf2caacf9ce3a71cfeca469ac4be2fa8"); 
                aes.IV = Encoding.UTF8.GetBytes("e4d0b78eb4aa6048");
                // Creates a decryptor to perform the transformation
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                // Opens a memory stream to hold the encrypted data during decryption
                using (var memStream = new System.IO.MemoryStream(Convert.FromBase64String(encryptedData)))
                {
                    using (var cryptoStream = new CryptoStream(memStream, decryptor, CryptoStreamMode.Read))
                    using (var streamReader = new System.IO.StreamReader(cryptoStream))
                    {
                        // Reads the decrypted data from the streamReader and returns it as a string
                        return streamReader.ReadToEnd();
                    }
                }
            }
        }

        private string CreateFile(string csvData, string fileType)
        {
            // Checks the file type selected and creates the appropriate file in the same directory as the program
            // Then uses WriteAllText to write the data to the file, overwriting any existing file with the same name
            if (fileType == "CSV")
            {
                string filePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Clients.csv");
                System.IO.File.WriteAllText(filePath, csvData);
            }
            else if (fileType == "TXT")
            {
                string filePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Clients.txt");
                System.IO.File.WriteAllText(filePath, csvData);
            }
            // Returns an error if the file type is not selected or is invalid
            // this should never happen as the GUI only allows for CSV and TXT to be selected but exists as a precaution
            else
            {
                throw new ArgumentException("Invalid file type. Please specify 'CSV' or 'TXT'.");
            }
            return csvData;
        }

        private void ImportFile(string filePath)
        {
            // Checks that the file exists before attempting to read it, displays an error if it does not
            if (!System.IO.File.Exists(filePath))
            {
                MessageBox.Show("File not found: " + filePath);
                return;
            }
            // Uses ReadAllText to store the file data as a string
            string csvData = System.IO.File.ReadAllText(filePath);
            // Clears the current database to prepare it to accept the new data
            ClearDatabase();
            // Runs function to import file information to database
            GetDataFromFile(csvData);
            // Loads new client information
            LoadClients();
        }

        private void GetDataFromFile(string csvData)
        {
            // Starts by running the decrypt function to get the actual file information
            csvData = DecryptData(csvData);
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Seperates the data into rows and removes any empty entries
                string[] lines = csvData.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                // Iterates through the array of rows starting from the second to skip the header
                for (int i = 1; i < lines.Length; i++)
                {
                    // Seperates the data in the row by commas to get each individual piece of data
                    string[] values = lines[i].Split(',');
                    // Checks that all the data coloumns are in the array before adding the client
                    if (values.Length == 7)
                    {
                        // Creates a new client record from the imported information
                        // Then adds it using the ImportClient Function to avoid automatic id incrementation
                        var client = new Client(Convert.ToInt32(values[0]), values[1], values[2], values[3], values[4], values[5], values[6]);
                        Client.ImportClient(client, connectionString);
                    }
                }
            }
        }
    }
}

