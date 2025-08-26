using Microsoft.VisualBasic;
using SQLite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfSQLiteNetPCL.Model;

namespace WpfSQLiteNetPCL.Service
{
    
    /// <summary>
    /// Just a wrapper class for accessing the SQLite database
    /// This could be a singleton, but later we will see a more elegant way of acceesing our classes (Instances)
    /// </summary>
    class DBService
    {
        //public string DbPath { get; set; } = @"c:\tmp\CarsDb.db";
        public string DbPath { get; set; } = "CarsDb.db";
        private SQLiteAsyncConnection? dbConnection;

        //Lazy initialization of DB
        async Task Init()
        {
            if (dbConnection is not null)
                return;

            SQLitePCL.Batteries.Init();
            dbConnection = new SQLiteAsyncConnection(DbPath);
            var result = await dbConnection.CreateTableAsync<Car>();

        }

        /// <summary>
        /// fetch all item entries
        /// </summary>
        /// <returns></returns>
        public async Task<List<Car>> GetCarsAsync()
        {
            await Init();
            return await dbConnection.Table<Car>().ToListAsync();
        }

        /// <summary>
        /// Save an Item to the DB, if the item PK exists, then just update the existing item
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public async Task<int> SaveCarAsync(Car car)
        {
            await Init();
            if (car.ID != 0)
            {
                return await dbConnection.UpdateAsync(car);
            }
            else
            {
                return await dbConnection.InsertAsync(car);
            }

        }

        /// <summary>
        /// Using SQL for fetching all items
        /// </summary>
        /// <returns></returns>
        public async Task<List<Car>> GetCarAsyncWithSQL()
        {
            await Init();

            //sql version
            //return await dbConnection.QueryAsync<Car>("SELECT * FROM [Car] WHERE [ID] = 1");

            //linq version
            return await dbConnection.Table<Car>().Where(car => car.ID == 1).ToListAsync();
        }
    }
}
