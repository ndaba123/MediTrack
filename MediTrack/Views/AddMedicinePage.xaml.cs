using Plugin.LocalNotification;
using MediTrack.Models;
using MediTrack.Services;

namespace MediTrack.Views
{
    public partial class AddMedicinePage : ContentPage
    {
        private readonly MedicineDatabaseService _databaseService;

        public AddMedicinePage(MedicineDatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
        }

        private async void OnSaveMedicineClicked(object sender, EventArgs e)
        {
            if (NameEntry.Text == null || NameEntry.Text == "" || DosageEntry.Text == null || DosageEntry.Text == "" || FrequencyEntry.Text == null ||FrequencyEntry.Text == "")
            {
                await DisplayAlert("Error", "Please fill all fields", "OK");
                return;
            }
            var medicine = new Medicine
            {
                Name = NameEntry.Text,
                Dosage = DosageEntry.Text,
                Frequency = FrequencyEntry.Text,
                ScheduledTime = TimePickerControl.Time,
                StartDate = StartDatePickerControl.Date,
                EndDate = EndDatePickerControl.Date,
                IsTaken = false
            };
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                var request = new NotificationRequest
                {
                    NotificationId = medicine.Id,
                    Title = "Medicine Reminder",
                    Description = "Time to take " + medicine.Name,
                    Schedule = new NotificationRequestSchedule
                    {
                        NotifyTime = DateTime.Today.Add(medicine.ScheduledTime)
                    }
                };

                await LocalNotificationCenter.Current.Show(request);
            }
            else
            {
                await DisplayAlert("Reminder", "Medicine saved. Notification testing is available on Android.", "OK");
            }
            await _databaseService.AddMedicineAsync(medicine);
            await DisplayAlert("Success", "Medicine saved successfully", "OK");
            NameEntry.Text = "";
            DosageEntry.Text = "";
            FrequencyEntry.Text = "";
            TimePickerControl.Time = DateTime.Now.TimeOfDay;
            StartDatePickerControl.Date = DateTime.Today;
            EndDatePickerControl.Date = DateTime.Today;
        }
    }
}