using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace AVA_EquipmentToolv1.Data;

public class DatabaseService
{
    private readonly string _connectionString;

    public string DatabasePath { get; }

    public DatabaseService()
    {
        string localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        string applicationFolder = Path.Combine(
            localAppData,
            "ProjectCG",
            "EquipmentTool");

        Directory.CreateDirectory(applicationFolder);

        DatabasePath = Path.Combine(
            applicationFolder,
            "EquipmentTool.db");

        _connectionString = $"Data Source={DatabasePath}";
    }

    public void OpenConnection()
    {
        using SqliteConnection connection = new(_connectionString);
        connection.Open();
    }
}
