using TodoApp.Data;

namespace TodoApp;

public partial class App : Application
{
    public static TodoDatabase Database { get; private set; }

    public App()
    {
        InitializeComponent();

        Database = new TodoDatabase();
        MainPage = new AppShell();
    }
}