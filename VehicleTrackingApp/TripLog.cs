using SQLite; // Required namespace

namespace VehicleTrackingApp
{
    public class TripLog
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; } // Internal DB ID

        // "User-defined identifier" from the scenario
        public string TripId { get; set; }

        // "Geolocation data (latitude/longitude string)"
        public string GeoLocation { get; set; }

        public DateTime Timestamp { get; set; }
    }
}