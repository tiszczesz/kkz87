using System;
using Microsoft.Data.Sqlite;

namespace cw10_models.Models;

public class DepsRepo
{
     private string? connString;
     public DepsRepo(IConfiguration configuration)
     {
        connString = configuration.GetConnectionString("sqlite")
              ??"Data Source=appdb.db";
     }
     public List<Department> GetDepartments()
    {
        using SqliteConnection conn = new SqliteConnection(connString);
        using SqliteCommand command = conn.CreateCommand();
        command.CommandText = "SELECT * FROM Departments";
        conn.Open();        
        using SqliteDataReader reader = command.ExecuteReader();
        List<Department> departments = new();
        while (reader.Read())
        {
            departments.Add(
                new Department
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.GetString(2),                   
                }
            );
        }
        conn.Close();
        return departments;
    }

    public void InsertDepartment(Department department)
    {
        using SqliteConnection conn = new SqliteConnection(connString);
        using SqliteCommand command = conn.CreateCommand();
        command.CommandText = @"
            INSERT INTO Departments(name, description)
            VALUES(@name, @description);";
        command.Parameters.AddWithValue("@name", department.Name);
        command.Parameters.AddWithValue("@description", department.Description);
        conn.Open();
        command.ExecuteNonQuery();
    }
}
