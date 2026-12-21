using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace CilentRegSystem
{
    public class Client
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string Phone_number { get; set; }
        public string Email { get; set; }
        public string Product_Category { get; set; }

        // The builder for the Client class
        public Client(int id, string firstName, string lastName, string address, string phone_number, string email, string product_Category)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Address = address;
            Phone_number = phone_number;
            Email = email;
            Product_Category = product_Category;
        }

        // Add Client Function
        public static void AddClient(Client client, string connectionString)
        {
            // Opens an SQL connection using the connection string
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Creates an Insert query that references all the client information to be added
                string insertQuery = "insert into Client ([First Name], [Last Name], Address, [Phone Number], Email, [Product Category]) values (@FirstName, @LastName, @Address, @Phone_number, @Email, @Product_Category)";
                using (var command = new SqlCommand(insertQuery, connection))
                {
                    // Uses AddWithValue to insert information from the Client class into the query
                    command.Parameters.AddWithValue("@FirstName", client.FirstName);
                    command.Parameters.AddWithValue("@LastName", client.LastName);
                    command.Parameters.AddWithValue("@Address", client.Address);
                    command.Parameters.AddWithValue("@Phone_number", client.Phone_number);
                    command.Parameters.AddWithValue("@Email", client.Email);
                    command.Parameters.AddWithValue("@Product_Category", client.Product_Category);
                    // Executes the query on the Database
                    command.ExecuteNonQuery();
                }
            }
        }

        // Alternate Add function that enables Identity Insert before the query in order to bypass client IDs being incremented when not neccisary
        public static void ImportClient(Client client, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Queries the Database to enable Identity Insert
                using (var command = new SqlCommand("Set Identity_Insert Client ON;", connection))
                {
                    command.ExecuteNonQuery();
                }
                // Runs the same query as AddClient exept also includes the ID as the ID will not be automatically filled in
                string insertQuery = "insert into Client (ID, [First Name], [Last Name], Address, [Phone Number], Email, [Product Category]) values (@Id, @FirstName, @LastName, @Address, @Phone_number, @Email, @Product_Category)";
                using (var command = new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", client.Id);
                    command.Parameters.AddWithValue("@FirstName", client.FirstName);
                    command.Parameters.AddWithValue("@LastName", client.LastName);
                    command.Parameters.AddWithValue("@Address", client.Address);
                    command.Parameters.AddWithValue("@Phone_number", client.Phone_number);
                    command.Parameters.AddWithValue("@Email", client.Email);
                    command.Parameters.AddWithValue("@Product_Category", client.Product_Category);
                    command.ExecuteNonQuery();
                }
                // Disables Identity Insert after the query to avoid potential issues with other queries
                using (var command = new SqlCommand("Set Identity_Insert Client OFF;", connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        // Basic Delete function for a Client
        public static void RemoveClient(int clientId, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Queries a delete with the inserted ID
                string deleteQuery = "delete from Client where Id = @Id";
                using (var command = new SqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", clientId);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Function to update an existing Client REcord
        public static void UpdateClient(Client client, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // runs a Update Query that adds all the New client information and applies it Where the inputted ID is
                string updateQuery = "update Client set [First Name] = @FirstName, [Last Name] = @LastName, Address = @Address, [Phone Number] = @Phone_number, Email = @Email, [Product Category] = @Product_Category where Id = @Id";
                using (var command = new SqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", client.Id);
                    command.Parameters.AddWithValue("@FirstName", client.FirstName);
                    command.Parameters.AddWithValue("@LastName", client.LastName);
                    command.Parameters.AddWithValue("@Address", client.Address);
                    command.Parameters.AddWithValue("@Phone_number", client.Phone_number);
                    command.Parameters.AddWithValue("@Email", client.Email);
                    command.Parameters.AddWithValue("@Product_Category", client.Product_Category);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Function to check if a specified Client exists aready 
        public static bool ClientExists(string firstName, string lastName, string address, string phone_number, string email, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Queries a select count with all the client information
                string selectQuery = "select count(*) from Client where [First Name] = @FirstName and [Last Name] = @LastName and Address = @Address and [Phone Number] = @Phone_number and Email = @Email";
                using (var command = new SqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", firstName);
                    command.Parameters.AddWithValue("@LastName", lastName);
                    command.Parameters.AddWithValue("@Address", address);
                    command.Parameters.AddWithValue("@Phone_number", phone_number);
                    command.Parameters.AddWithValue("@Email", email);
                    int count = (int)command.ExecuteScalar();
                    // If the result is 0 client does not exist, if it is 1 it does exists and returns true or false depending on the result
                    return count > 0;
                }
            }
        }

        // Function to check if a client id is in use
        public static bool ClientExistsById(int clientId, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Uses same logic as the other check but only checks for the ID
                string selectQuery = "select count(*) from Client where Id = @Id";
                using (var command = new SqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", clientId);
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        // Function to load all client information for Display purposes
        public static List<Client> LoadAllClients(string connectionString)
        {
            // Creates a new list of Clients to store this information
            List<Client> clients = new List<Client>();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Runs a Select query to get all Client information from the database
                string selectQuery = "select Id, [First Name], [Last Name], Address, [Phone Number], Email, [Product Category] from Client";
                using (var command = new SqlCommand(selectQuery, connection))
                // Opens a reader to process the queried data
                using (var reader = command.ExecuteReader())
                {
                    // the reader automatically iterates through the data so a while loop is used to keep writing data while its open
                    while (reader.Read())
                    {
                        // Uses GetInt and GetString to convert the reader results to the client format
                        int id = reader.GetInt32(0);
                        string firstName = reader.GetString(1);
                        string lastName = reader.GetString(2);
                        string address = reader.GetString(3);
                        string phone_number = reader.GetString(4);
                        string email = reader.GetString(5);
                        string product_Category = reader.GetString(6);
                        // Takes all the gathered data and builds Client information and adds it to the array
                        clients.Add(new Client(id, firstName, lastName, address, phone_number, email, product_Category));
                    }
                }
            }
            // returns the complete array of all current client records
            return clients;
        }
    }
}
