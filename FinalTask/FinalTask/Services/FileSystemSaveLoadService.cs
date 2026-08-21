using System;
using System.IO;
using System.Text.Json;

namespace FinalTask.Services
{
    public class FileSystemSaveLoadService<T> : ISaveLoadService<T>
    {
        private readonly string directoryPath;

        public FileSystemSaveLoadService(string directoryPath)
        {
            this.directoryPath = directoryPath;
        }

        public void SaveData(T data, string identifier)
        {
            this.EnsureDirectoryExists();

            string filePath = Path.Combine(this.directoryPath, identifier + ".txt");
            string json = JsonSerializer.Serialize(data);

            File.WriteAllText(filePath, json);
        }

        public T LoadData(string identifier)
        {
            this.EnsureDirectoryExists();

            string filePath = Path.Combine(this.directoryPath, identifier + ".txt");

            if (!File.Exists(filePath))
            {
                return default;
            }

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<T>(json);
        }

        private void EnsureDirectoryExists()
        {
            if (!Directory.Exists(this.directoryPath))
            {
                Directory.CreateDirectory(this.directoryPath);
            }
        }
    }
}