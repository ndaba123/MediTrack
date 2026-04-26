using MediTrack.Models;
using MediTrack.Services;

namespace MediTrack.Views;

public partial class MedicineListPage : ContentPage
{
    private readonly MedicineDatabaseService _databaseService;

    public MedicineListPage(MedicineDatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadMedicines();
    }

    private async Task LoadMedicines()
    {
        var medicines = await _databaseService.GetMedicinesAsync();
        MedicineCollection.ItemsSource = medicines;
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        int medicineId = Convert.ToInt32(button?.CommandParameter);
        var medicines = await _databaseService.GetMedicinesAsync();
        var medicineToDelete = medicines.FirstOrDefault(m => m.Id == medicineId);
        if (medicineToDelete != null)
        {
            await _databaseService.DeleteMedicineAsync(medicineToDelete);
            await DisplayAlert("Deleted", "Medicine deleted successfully", "OK");
            await LoadMedicines();
        }
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        int medicineId = Convert.ToInt32(button?.CommandParameter);
        var medicines = await _databaseService.GetMedicinesAsync();
        var medicineToEdit = medicines.FirstOrDefault(m => m.Id == medicineId);
        if (medicineToEdit != null)
        {
            await Navigation.PushAsync(new EditMedicinePage(_databaseService, medicineToEdit));
        }
    }
}