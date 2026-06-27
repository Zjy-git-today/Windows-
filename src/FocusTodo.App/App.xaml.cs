using System.IO;
using System.Windows;
using FocusTodo.App.ViewModels;
using FocusTodo.Core.Services;
using FocusTodo.Data.Database;
using FocusTodo.Data.Repositories;

namespace FocusTodo.App;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FocusTodo");
        Directory.CreateDirectory(appData);
        var databasePath = Path.Combine(appData, "focustodo.db");

        var connectionFactory = new SqliteConnectionFactory(databasePath);
        var initializer = new DatabaseInitializer(connectionFactory);
        await initializer.InitializeAsync();

        var taskRepository = new SqliteTaskRepository(connectionFactory);
        var sessionRepository = new SqlitePomodoroSessionRepository(connectionFactory);
        var completionRepository = new SqlitePomodoroCompletionRepository(connectionFactory);
        var taskService = new TaskService(taskRepository);
        var pomodoroService = new PomodoroService(taskRepository, sessionRepository, completionRepository);
        var statisticsService = new StatisticsService(taskRepository, sessionRepository);
        var viewModel = new MainViewModel(taskService, pomodoroService, statisticsService);
        await viewModel.LoadAsync();

        var window = new MainWindow
        {
            DataContext = viewModel
        };
        window.Show();
    }
}
