using MediTrack.Services;

namespace MediTrack.Views;

public partial class HistoryPage : ContentPage
{
    private readonly MedicineDatabaseService _databaseService;

    public HistoryPage(MedicineDatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var medicines = await _databaseService.GetMedicinesAsync();

        HistoryCollection.ItemsSource = medicines;
    }
}