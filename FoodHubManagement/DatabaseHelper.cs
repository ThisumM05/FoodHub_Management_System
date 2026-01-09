using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public class DatabaseHelper
    {
        private static string connectionString = @"Server=localhost;Database=FoodHubDB;Integrated Security=true;";
        
        // Alternative connection string for SQL Server Authentication
        // private static string connectionString = @"Server=localhost;Database=FoodHubManagement;User Id=FoodHubUser;Password=FoodHub2024!;";

        public static SqlConnection GetConnection()
        {
            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                return connection;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                HandleSqlException(sqlEx, "executing query");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing query: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int result = 0;
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        result = command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                HandleSqlException(sqlEx, "executing command");
                result = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing command: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                result = -1;
            }
            return result;
        }

        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object result = null;
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        result = command.ExecuteScalar();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                HandleSqlException(sqlEx, "executing scalar query");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing scalar query: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return result;
        }

        // Enhanced method to execute commands with transaction support
        public static bool ExecuteTransaction(string[] queries, SqlParameter[][] parameters = null)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            for (int i = 0; i < queries.Length; i++)
                            {
                                using (SqlCommand command = new SqlCommand(queries[i], connection, transaction))
                                {
                                    if (parameters != null && parameters[i] != null)
                                    {
                                        command.Parameters.AddRange(parameters[i]);
                                    }
                                    command.ExecuteNonQuery();
                                }
                            }
                            transaction.Commit();
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                HandleSqlException(sqlEx, "executing transaction");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing transaction: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Method to handle SQL exceptions with specific error codes
        private static void HandleSqlException(SqlException sqlEx, string operation)
        {
            string errorMessage = "";
            
            switch (sqlEx.Number)
            {
                case 2: // Timeout expired
                    errorMessage = "Database connection timeout. Please try again.";
                    break;
                case 18: // Login failed
                    errorMessage = "Database login failed. Please check connection settings.";
                    break;
                case 515: // Cannot insert NULL
                    errorMessage = "Required information is missing. Please fill all required fields.";
                    break;
                case 547: // Foreign key constraint violation
                    errorMessage = "Cannot perform this operation because it would violate data relationships. " +
                                 "Please ensure all related records are handled properly.";
                    break;
                case 2601: // Duplicate key
                case 2627: // Unique constraint violation
                    errorMessage = "This information already exists in the database. Please use different values.";
                    break;
                case 8152: // String or binary data would be truncated
                    errorMessage = "The information entered is too long. Please reduce the length of your input.";
                    break;
                default:
                    if (sqlEx.Message.Contains("CHECK constraint"))
                    {
                        errorMessage = "The data entered does not meet the required validation rules. " +
                                     "Please check your input values.";
                    }
                    else
                    {
                        errorMessage = $"Database error while {operation}: {sqlEx.Message}";
                    }
                    break;
            }
            
            MessageBox.Show(errorMessage, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Method to check if a record exists before attempting operations
        public static bool RecordExists(string tableName, string keyColumn, object keyValue)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM {tableName} WHERE {keyColumn} = @KeyValue";
                SqlParameter[] parameters = {
                    new SqlParameter("@KeyValue", keyValue)
                };
                
                object result = ExecuteScalar(query, parameters);
                return Convert.ToInt32(result) > 0;
            }
            catch
            {
                return false;
            }
        }

        // Method to get foreign key dependencies
        public static int GetDependentRecordCount(string parentTable, string parentKey, object parentValue, 
                                                string childTable, string foreignKey)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM {childTable} WHERE {foreignKey} = @ParentValue";
                SqlParameter[] parameters = {
                    new SqlParameter("@ParentValue", parentValue)
                };
                
                object result = ExecuteScalar(query, parameters);
                return Convert.ToInt32(result);
            }
            catch
            {
                return 0;
            }
        }
    }
}