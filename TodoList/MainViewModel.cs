using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace TodoList
{
    class MainViewModel : INotifyPropertyChanged
    {
        private string _newTaskTitle = "";
        public string NewTaskTitle{
            get=> _newTaskTitle;
            set { if (value == _newTaskTitle) return;
            _newTaskTitle = value;
                OnPropertyChanged();
            }
            }
        public ObservableCollection<TaskModel> Tasks { get; } = new ObservableCollection<TaskModel>() {};
        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }

        public MainViewModel()
        {
            AddTaskCommand = new Command(AddTask);
            DeleteTaskCommand = new Command<TaskModel>(DeleteTask);
        }

        private void AddTask()
        {
            if (string.IsNullOrEmpty(NewTaskTitle))
            {
                return;
            }

            Tasks.Insert(0,new TaskModel { Title = NewTaskTitle, Status=false });
            NewTaskTitle = "";
        }

        private void DeleteTask(TaskModel task)
        {
            if (task != null)
            {
                Tasks.Remove(task);
            }
        }



        
       
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class StatusToTextDecorationConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool status && status)
            {
                return TextDecorations.Strikethrough;
            }
            return TextDecorations.None;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}
