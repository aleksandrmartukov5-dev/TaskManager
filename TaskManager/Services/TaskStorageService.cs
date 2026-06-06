using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Services
{
    public class TaskStorageService
    {
        private readonly string _storageFile;

        public TaskStorageService()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolder = Path.Combine(appDataPath, "TaskManager");

            if (!Directory.Exists(appFolder))
                Directory.CreateDirectory(appFolder);

            _storageFile = Path.Combine(appFolder, "tasks.json");
        }

        public List<TaskItem> LoadTasks()
        {
            try
            {
                if (File.Exists(_storageFile))
                {
                    var json = File.ReadAllText(_storageFile);
                    return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
                }
            }
            catch { }
            return new List<TaskItem>();
        }

        public void SaveTasks(List<TaskItem> tasks)
        {
            try
            {
                var json = JsonSerializer.Serialize(tasks);
                File.WriteAllText(_storageFile, json);
            }
            catch { }
        }
    }
}