using SQLite;
using MediTrack.Models;

namespace MediTrack.Services
{
    public class MedicineDatabaseService
    {
        private SQLiteAsyncConnection _database;

        public async Task InitAsync()
        {
            if (_database != null)
            {
                return;
            }
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "meditrack.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<Medicine>();
        }

        public async Task<List<Medicine>> GetMedicinesAsync()
        {
            await InitAsync();
            return await _database.Table<Medicine>().ToListAsync();
        }

        public async Task<int> AddMedicineAsync(Medicine medicine)
        {
            await InitAsync();
            return await _database.InsertAsync(medicine);
        }

        public async Task<int> UpdateMedicineAsync(Medicine medicine)
        {
            await InitAsync();
            return await _database.UpdateAsync(medicine);
        }

        public async Task<int> DeleteMedicineAsync(Medicine medicine)
        {
            await InitAsync();
            return await _database.DeleteAsync(medicine);
        }
    }
}