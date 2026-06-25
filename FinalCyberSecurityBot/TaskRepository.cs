using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace FinalCyberSecurityBot
{
    public class TaskRepository
    {
        private const string ServerConnectionString = "server=localhost;port=3306;user id=root;password=;SslMode=none;";
        private const string ConnectionString = "server=localhost;port=3306;database=cybersecurity_bot;user id=root;password=;SslMode=none;";

        public void EnsureDatabase()
        {
            using MySqlConnection serverConnection = new MySqlConnection(ServerConnectionString);
            serverConnection.Open();

            using MySqlCommand createDatabaseCommand = new MySqlCommand("CREATE DATABASE IF NOT EXISTS cybersecurity_bot;", serverConnection);
            createDatabaseCommand.ExecuteNonQuery();

            using MySqlConnection connection = new MySqlConnection(ConnectionString);
            connection.Open();

            string sql = @"
CREATE TABLE IF NOT EXISTS cybersecurity_tasks (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(150) NOT NULL,
    description TEXT NOT NULL,
    reminder_date DATETIME NULL,
    is_completed TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);";

            using MySqlCommand command = new MySqlCommand(sql, connection);
            command.ExecuteNonQuery();
        }

        public List<TaskItem> GetAll()
        {
            List<TaskItem> tasks = new List<TaskItem>();

            using MySqlConnection connection = new MySqlConnection(ConnectionString);
            connection.Open();

            string sql = "SELECT id, title, description, reminder_date, is_completed FROM cybersecurity_tasks ORDER BY is_completed, reminder_date IS NULL, reminder_date, id DESC;";
            using MySqlCommand command = new MySqlCommand(sql, connection);
            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                tasks.Add(new TaskItem
                {
                    Id = reader.GetInt32("id"),
                    Title = reader.GetString("title"),
                    Description = reader.GetString("description"),
                    ReminderDate = reader.IsDBNull(reader.GetOrdinal("reminder_date")) ? null : reader.GetDateTime("reminder_date"),
                    IsCompleted = reader.GetBoolean("is_completed")
                });
            }

            return tasks;
        }

        public int Add(TaskItem task)
        {
            using MySqlConnection connection = new MySqlConnection(ConnectionString);
            connection.Open();

            string sql = "INSERT INTO cybersecurity_tasks (title, description, reminder_date, is_completed) VALUES (@title, @description, @reminderDate, @isCompleted); SELECT LAST_INSERT_ID();";
            using MySqlCommand command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@title", task.Title);
            command.Parameters.AddWithValue("@description", task.Description);
            object reminderValue = task.ReminderDate.HasValue ? task.ReminderDate.Value : DBNull.Value;
            command.Parameters.AddWithValue("@reminderDate", reminderValue);
            command.Parameters.AddWithValue("@isCompleted", task.IsCompleted);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        public void MarkCompleted(int id)
        {
            using MySqlConnection connection = new MySqlConnection(ConnectionString);
            connection.Open();

            using MySqlCommand command = new MySqlCommand("UPDATE cybersecurity_tasks SET is_completed = 1 WHERE id = @id;", connection);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using MySqlConnection connection = new MySqlConnection(ConnectionString);
            connection.Open();

            using MySqlCommand command = new MySqlCommand("DELETE FROM cybersecurity_tasks WHERE id = @id;", connection);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }
    }
}
