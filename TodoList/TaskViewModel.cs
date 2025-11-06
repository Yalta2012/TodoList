using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace TodoList
{
    //public class TaskViewModel : INotifyPropertyChanged
    //{
    //    private readonly TaskModel _model;

    //    public TaskViewModel(TaskModel model)
    //    {
    //        _model = model;
    //        // Подписываемся на изменения модели
    //        _model.PropertyChanged += OnModelPropertyChanged;
    //    }

    //    public string Title => _model.Title;

    //    public bool IsCompleted
    //    {
    //        get => _model.IsCompleted;
    //        set => _model.IsCompleted = value;
    //    }

    //    // Вычисляемое свойство для стиля (UI-логика)
    //    public string TextDecoration => IsCompleted ? "Strikethrough" : "None";



    //    private void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    //    {
    //        // Когда меняется модель, уведомляем View об изменении зависимых свойств
    //        switch (e.PropertyName)
    //        {
    //            case nameof(TaskModel.IsCompleted):
    //                OnPropertyChanged(nameof(IsCompleted));
    //                OnPropertyChanged(nameof(TextDecoration));
    //                OnPropertyChanged(nameof(TextColor));
    //                break;
    //            case nameof(TaskModel.Title):
    //                OnPropertyChanged(nameof(Title));
    //                break;
    //        }
    //    }

    //    public event PropertyChangedEventHandler PropertyChanged;
    //    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    //    {
    //        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    //    }
    //}

}
