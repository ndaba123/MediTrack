using MediTrack.Services;
using MediTrack.Views;

namespace MediTrack;

public partial class App : Application
{
    public App(MedicineDatabaseService databaseService)
    {
        InitializeComponent();

        MainPage = new NavigationPage(new DashboardPage(databaseService));
    }
}