using SQLite;

namespace VehicleTrackingApp
{
    public class DatabaseService
    {
        private const string DbName = "VehicleData.db3";
        private static string DbPath => Path.Combine(FileSystem.AppDataDirectory, DbName);

        private SQLiteAsyncConnection _database;

        public async Task Init()
        {
            if (_database != null)
                return;

            _database = new SQLiteAsyncConnection(DbPath);
            await _database.CreateTableAsync<TripLog>();
        }

        public async Task SaveTripAsync(string tripId, string location)
        {
            await Init();
            var newLog = new TripLog
            {
                TripId = tripId,
                GeoLocation = location,
                Timestamp = DateTime.Now
            };
            await _database.InsertAsync(newLog);
        }

        // --- NEW METHOD: GET ALL TRIPS ---
        public async Task<List<TripLog>> GetTripsAsync()
        {
            await Init();
            // Get all logs, sorted by newest first
            return await _database.Table<TripLog>().OrderByDescending(x => x.Timestamp).ToListAsync();
        }
    }
}