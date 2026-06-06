using System.Windows;
using System.Windows.Controls;
using TaskManager.Models;
using TaskManager.ViewModels;

namespace TaskManager.Views
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;
        }

        private void CheckBox_Changed(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            if (checkBox?.DataContext is TaskItem task)
            {
                task.IsCompleted = checkBox.IsChecked ?? false;
                _viewModel.SaveTasks();
                _viewModel.UpdateStats();
            }
        }
    }
}