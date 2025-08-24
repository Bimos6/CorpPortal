using CorpPortal.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;

namespace CorpPortal
{
    class DBconnection
    {

        private static string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CorpPortalDB;";

        public static List<string> Auth(string username, string password)
        {
            string query = "SELECT Users.user_id, Users.full_name, Users.phone, Users.login, Departments.department_name FROM Users INNER JOIN Departments ON Users.department_id = Departments.department_id WHERE Users.login = @Username AND Users.password = @Password;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var userdata = new List<string>();

                try
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                userdata.Add(Convert.ToString(reader.GetInt32(0)));
                                userdata.Add(reader.GetString(1));
                                userdata.Add(reader.GetString(2));
                                userdata.Add(reader.GetString(3));
                                userdata.Add(reader.GetString(4));
                            }


                            return userdata;
                        }
                    }
                       
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);

                    return null;
                }
                finally
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

        public static List<TasksModel> TaskView()
        {
            string query = "SELECT Tasks.*, Users.login FROM Tasks INNER JOIN Users ON Tasks.author_id = Users.user_id WHERE Tasks.user_id = @profile_id;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var tasks = new List<TasksModel>();

                try
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@profile_id", Profile.UserId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                tasks.Add(new TasksModel
                                {
                                    TaskId = reader.GetInt32(0),
                                    TaskName = reader.GetString(1),
                                    Status = Convert.ToString(reader.GetBoolean(4)),
                                    DueDate = reader.GetString(2),
                                    Author = reader.GetString(7),
                                    Description = reader.GetString(3)
                                });
                            }


                            return tasks;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);

                    return null;
                }
                finally
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

        public static List<EmployeesModel> EmployeeView()
        {

            string query = "SELECT Users.user_id, Users.full_name, Users.login, Departments.department_name FROM Users INNER JOIN Departments ON Users.department_id = Departments.department_id;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var employee = new List<EmployeesModel>();

                try
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employee.Add(new EmployeesModel
                            {
                                EmployeeId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Position = reader.GetString(2),
                                Department = reader.GetString(3),
                            });
                        }


                        return employee;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);

                    return null;
                }
                finally
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

        public static List<DocumentsModel> DocumentView()
        {

            string query = "SELECT Documents.title, Documents.create_date, Documents.doc, Users.login FROM Documents INNER JOIN Users ON Documents.user_id = Users.user_id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var documents = new List<DocumentsModel>();

                try
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            documents.Add(new DocumentsModel
                            {
                                DocumentName = reader.GetString(0),
                                CreationDate = reader.GetString(1),
                                Author = reader.GetString(3),
                                Doc = (byte[])reader["doc"]
                            });
                        }


                        return documents;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);

                    return null;
                }
                finally
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

        public static void AddEmployee(string login, string password, string full_name, string phone, string department_id, string role_id)
        {

            string query = "INSERT INTO Users (login, password, full_name, phone, department_id, role_id) VALUES (@login, @password, @full_name, @phone, @department_id, @role_id)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@login", login);
                        command.Parameters.AddWithValue("@password", password);
                        command.Parameters.AddWithValue("@full_name", full_name);
                        command.Parameters.AddWithValue("@phone", phone);
                        command.Parameters.AddWithValue("@department_id", department_id);
                        command.Parameters.AddWithValue("@role_id", role_id);

                        command.ExecuteReader();
                        MessageBox.Show("Сотрудник добавлен");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
                finally
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

        public static void CreateTask(string task_name, string term, string description, string status, string user_id, string author_id)
        {

            string query = "INSERT INTO Tasks (task_name, term, description, status, user_id, author_id) VALUES (@task_name, @term, @description, @status, @user_id, @author_id)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@task_name", task_name);
                        command.Parameters.AddWithValue("@term", term);
                        command.Parameters.AddWithValue("@description", description);
                        command.Parameters.AddWithValue("@status", status);
                        command.Parameters.AddWithValue("@user_id", user_id);
                        command.Parameters.AddWithValue("@author_id", author_id);

                        command.ExecuteReader();
                        MessageBox.Show("Задача добавлена");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
                finally
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

        public static void LoadDocument(string title, string user_id,string path)
        {

            string query = "INSERT INTO Documents (title, create_date, user_id, doc) VALUES (@title, @create_date, @user_id, @fileData);";

            byte[] fileData = File.ReadAllBytes(path);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@title", title);
                        command.Parameters.AddWithValue("@create_date", DateTime.Now.ToString());
                        command.Parameters.AddWithValue("@user_id", user_id);
                        command.Parameters.AddWithValue("@fileData", fileData);


                        command.ExecuteReader();
                        MessageBox.Show("Файл загружен");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
                finally
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

        public static List<DepartmentModel> Departments()
        {

            string query = "SELECT * FROM Departments;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var departments = new List<DepartmentModel>();

                try
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            departments.Add(new DepartmentModel
                            {
                                Department_ID = reader.GetInt32(0),
                                Department_Name = reader.GetString(1),
                                Department_Phone = reader.GetString(2)
                            });
                        }


                        return departments;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);

                    return null;
                }
                finally
                {
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

    }
}
