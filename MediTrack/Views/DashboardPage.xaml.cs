using MediTrack.Services;

namespace MediTrack.Views;

public partial class DashboardPage : ContentPage
{
    private readonly MedicineDatabaseService _databaseService;

    public DashboardPage(MedicineDatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDashboard();
    }

    private async Task LoadDashboard()
    {
        var medicines = await _databaseService.GetMedicinesAsync();
        TodayMedicineCollection.ItemsSource = medicines;
        int total = medicines.Count;
        int completed = medicines.Count(m => m.IsTaken);
        TotalMedicinesLabel.Text = $"Total Medicines: {total}";
        CompletedMedicinesLabel.Text = $"Completed: {completed}";
    }

    private async void OnAddMedicineClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddMedicinePage(_databaseService));
    }

    private async void OnHistoryClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HistoryPage(_databaseService));
    }

    private async void OnMedicineListClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MedicineListPage(_databaseService));
    }

    private async void OnMarkAsTakenClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        int medicineId = Convert.ToInt32(button?.CommandParameter);
        var medicines = await _databaseService.GetMedicinesAsync();
        var medicine = medicines.FirstOrDefault(m => m.Id == medicineId);
        if (medicine != null && medicine.IsTaken == false)
        {
            medicine.IsTaken = true;
            await _databaseService.UpdateMedicineAsync(medicine);
            await DisplayAlert("Updated", "Medicine marked as taken", "OK");
            await LoadDashboard();
        }
    }
}