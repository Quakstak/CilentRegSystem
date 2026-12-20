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

        public static void AddClient(Client client, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Implement the logic to add the client to the database
                string insertQuery = "insert into Client ([First Name], [Last Name], Address, [Phone Number], Email, [Product Category]) values (@FirstName, @LastName, @Address, @Phone_number, @Email, @Product_Category)";
                using (var command = new SqlCommand(insertQuery, connection))
                {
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

        public static void OverwriteClient(Client client, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Implement the logic to add the client to the database
                using (var command = new SqlCommand("Set Identity_Insert Client ON;", connection))
                {
                    command.ExecuteNonQuery();
                }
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
                using (var command = new SqlCommand("Set Identity_Insert Client OFF;", connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void RemoveClient(int clientId, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Implement the logic to remove the client from the database
                string deleteQuery = "delete from Client where Id = @Id";
                using (var command = new SqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", clientId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateClient(Client client, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Implement the logic to update the client in the database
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

        public static void CreateUpdateClient(string connectionString, Client client)
        {
            if (ClientExistsById(client.Id, connectionString))
            {
                UpdateClient(client, connectionString);
            }
            else
            {
                AddClient(client, connectionString);
            }
        }

        public static bool ClientExists(string firstName, string lastName, string address, string phone_number, string email, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Implement the logic to check if the client exists in the database
                string selectQuery = "select count(*) from Client where [First Name] = @FirstName and [Last Name] = @LastName and Address = @Address and [Phone Number] = @Phone_number and Email = @Email";
                using (var command = new SqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", firstName);
                    command.Parameters.AddWithValue("@LastName", lastName);
                    command.Parameters.AddWithValue("@Address", address);
                    command.Parameters.AddWithValue("@Phone_number", phone_number);
                    command.Parameters.AddWithValue("@Email", email);
                    int count = (int)command.ExecuteScalar();
                    if (count > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }

        public static bool ClientExistsById(int clientId, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Implement the logic to check if the client exists in the database by Id
                string selectQuery = "select count(*) from Client where Id = @Id";
                using (var command = new SqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", clientId);
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public static List<Client> LoadAllClients(string connectionString)
        {
            List<Client> clients = new List<Client>();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                // Implement the logic to load all clients from the database
                string selectQuery = "select Id, [First Name], [Last Name], Address, [Phone Number], Email, [Product Category] from Client";
                int count = 0;
                using (var command = new SqlCommand(selectQuery, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string firstName = reader.GetString(1);
                        string lastName = reader.GetString(2);
                        string address = reader.GetString(3);
                        string phone_number = reader.GetString(4);
                        string email = reader.GetString(5);
                        string product_Category = reader.GetString(6);
                        clients.Add(new Client(id, firstName, lastName, address, phone_number, email, product_Category));
                    }
                }
            }
            return clients;
        }
    }
}
