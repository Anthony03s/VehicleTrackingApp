using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Networking;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using System.Collections.ObjectModel; // Required for Lists

namespace VehicleTrackingApp;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _dbService = new DatabaseService();

    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await UpdateVehicleTelemetry();

        // Load the list when app starts
        await LoadLogs();
    }

    // --- NEW: Load Logs Function ---
    private async Task LoadLogs()
    {
        var logs = await _dbService.GetTripsAsync();
        LogsCollectionView.ItemsSource = logs;
    }

    private async void OnSaveTripClicked(object sender, EventArgs e)
    {
        string tripId = TripIdEntry.Text;
        string currentGeo = $"{LatLabel.Text}, {LongLabel.Text}";

        if (string.IsNullOrWhiteSpace(tripId))
        {
            await DisplayAlert("Error", "Please enter a Trip ID", "OK");
            return;
        }

        await _dbService.SaveTripAsync(tripId, currentGeo);

        // Refresh the list immediately after saving
        await LoadLogs();

        TripIdEntry.Text = string.Empty;
    }

    // (Telemetry Logic remains exactly the same as before)
    private async Task UpdateVehicleTelemetry()
    {
        if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
        {
            ConnStatusLabel.Text = "CONNECTED";
            ConnStatusLabel.TextColor = Color.FromArgb("#4ADE80");
        }
        else
        {
            ConnStatusLabel.Text = "OFFLINE";
            ConnStatusLabel.TextColor = Colors.Red;
        }

        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
            var location = await Geolocation.Default.GetLocationAsync(request);

            if (location != null)
            {
                LatLabel.Text = location.Latitude.ToString("F5");
                LongLabel.Text = location.Longitude.ToString("F5");
                LastPingLabel.Text = $"Last Ping: {DateTime.Now:HH:mm:ss}";

                var vehiclePosition = new Location(location.Latitude, location.Longitude);
                var mapSpan = MapSpan.FromCenterAndRadius(vehiclePosition, Distance.FromKilometers(1));
                VehicleMap.MoveToRegion(mapSpan);

                VehicleMap.Pins.Clear();
                var pin = new Pin
                {
                    Label = "Vehicle TRK-88",
                    Address = "Sibu Sector",
                    Type = PinType.Place,
                    Location = vehiclePosition
                };
                VehicleMap.Pins.Add(pin);
            }
        }
        catch (Exception)
        {
            // Handle error silently or alert
        }
    }
}