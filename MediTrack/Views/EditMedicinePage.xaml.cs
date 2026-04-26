using MediTrack.Models;
using MediTrack.Services;

namespace MediTrack.Views;
public partial class EditMedicinePage : ContentPage
{
    private readonly MedicineDatabaseService _databaseService;
    private Medicine _medicine;

    public EditMedicinePage(MedicineDatabaseService databaseService, Medicine medicine)
    {
        InitializeComponent();
        _databaseService = databaseService;
        _medicine = medicine;

        NameEntry.Text = medicine.Name;
        DosageEntry.Text = medicine.Dosage;
        FrequencyEntry.Text = medicine.Frequency;
        TimePickerControl.Time = medicine.ScheduledTime;
        StartDatePickerControl.Date = medicine.StartDate;
        EndDatePickerControl.Date = medicine.EndDate;
    }

    private async void OnUpdateClicked(object sender, EventArgs e)
    {
        string message;

        if (NameEntry.Text == null || NameEntry.Text == "" || DosageEntry.Text == null || DosageEntry.Text == "" || FrequencyEntry.Text == null || FrequencyEntry.Text == "")
        {
            message = "Please fill all fields";
        }
        else
        {
            try
            {
                _medicine.Name = NameEntry.Text;
                _medicine.Dosage = DosageEntry.Text;
                _medicine.Frequency = FrequencyEntry.Text;
                _medicine.ScheduledTime = TimePickerControl.Time;
                _medicine.StartDate = StartDatePickerControl.Date;
                _medicine.EndDate = EndDatePickerControl.Date;

                await _databaseService.UpdateMedicineAsync(_medicine);
                message = "Medicine updated successfully";
                await Navigation.PopAsync();
            }
            catch
            {
                message = "Something went wrong while updating medicine";
            }
        }

        await DisplayAlert("Message", message, "OK");
    }
}