using TodoApp.Models;

namespace to_do_list;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTasks();
    }

    private async Task LoadTasks()
    {
        // Fetch tasks from SQLite and update the list
        TodoListView.ItemsSource = await App.Database.GetItemsAsync();
    }

    private async void OnAddTaskClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(NewTaskEntry.Text))
        {
            await App.Database.SaveItemAsync(new TodoItem { Title = NewTaskEntry.Text, IsDone = false });
            NewTaskEntry.Text = string.Empty;
            await LoadTasks();
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is TodoItem item)
        {
            await App.Database.DeleteItemAsync(item);
            await LoadTasks();
        }
    }

    private async void OnCheckBoxCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkBox && checkBox.BindingContext is TodoItem item)
        {
            item.IsDone = e.Value;
            await App.Database.SaveItemAsync(item);
        }
    }
}