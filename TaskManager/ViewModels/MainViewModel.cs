using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly TaskStorageService _storage;
        private ObservableCollection<TaskItem> _tasks;
        private string _newTaskTitle;
        private TaskItem _selectedTask;

        public MainViewModel()
        {
            _storage = new TaskStorageService();
            _tasks = new ObservableCollection<TaskItem>();

            LoadTasks();

            AddTaskCommand = new RelayCommand(_ => AddTask(), _ => CanAddTask());
            DeleteTaskCommand = new RelayCommand(DeleteTask, _ => true);
        }

        public ObservableCollection<TaskItem> Tasks
        {
            get => _tasks;
            set
            {
                _tasks = value;
                OnPropertyChanged();
                UpdateStats();
            }
        }

        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set
            {
                _newTaskTitle = value;
                OnPropertyChanged();
                (AddTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public TaskItem SelectedTask
        {
            get => _selectedTask;
            set
            {
                _selectedTask = value;
                OnPropertyChanged();
            }
        }

        public int TotalTasks => Tasks.Count;
        public int ActiveTasks => Tasks.Count(t => !t.IsCompleted);
        public int CompletedTasks => Tasks.Count(t => t.IsCompleted);

        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }

        private bool CanAddTask()
        {
            return !string.IsNullOrWhiteSpace(NewTaskTitle);
        }

        private void AddTask()
        {
            if (!CanAddTask()) return;

            var newTask = new TaskItem
            {
                Title = NewTaskTitle.Trim(),
                IsCompleted = false,
                CreatedDate = DateTime.Now
            };

            Tasks.Add(newTask);
            NewTaskTitle = "";
            SaveTasks();
            UpdateStats();
        }

        private void DeleteTask(object parameter)
        {
            if (parameter is TaskItem task)
            {
                Tasks.Remove(task);
                SaveTasks();
                UpdateStats();
            }
        }

        public void LoadTasks()
        {
            var tasks = _storage.LoadTasks();
            Tasks.Clear();
            foreach (var task in tasks)
            {
                Tasks.Add(task);
            }
            UpdateStats();
        }

        public void SaveTasks()
        {
            _storage.SaveTasks(Tasks.ToList());
        }

        public void UpdateStats()
        {
            OnPropertyChanged(nameof(TotalTasks));
            OnPropertyChanged(nameof(ActiveTasks));
            OnPropertyChanged(nameof(CompletedTasks));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}