using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using WpfSQLiteNetPCL.Model;
using WpfSQLiteNetPCL.Service;
using static System.Net.Mime.MediaTypeNames;

namespace WpfSQLiteNetPCL.ViewModel
{
    class VehicleViewModel: Bindable
    {
        ObservableCollection<Model.Car>? cars;
        public ObservableCollection<Model.Car>? Cars
        {
            get { return cars; }
            set { cars = value; propertyIsChanged(); }
        }

        private Car? carCtx = null;

        public Car? CarCtx
        {
            get { return carCtx; }
            set { carCtx = value; propertyIsChanged(); }
        }

        private DBService? dbService = null;

        public VehicleViewModel()
        {
            dbService = new DBService();
            //test the observable colection databinding
            //Cars = new ObservableCollection<Model.Car>();
            //Cars.Add(new Model.Car { ID = 0, Brand = "Mercedes", Model = "190 EVO II" });
            CarCtx = new Model.Car { ID = 0, Brand = "Mercedes", Model = "190 EVO II" };       
        }

        public ICommand AddCarCmd => new ICommandBase(async (Object commandPara) =>
        {          
            var car = new Model.Car { ID = 0, Brand = CarCtx?.Brand, Model = CarCtx?.Model };
            
            await UpdateDB(car);

            //Cars.Add(car);  //Add the car to the UI after being stored by the DB, due to the PK autoincrement
            Cars.Insert(0, car);    //Use insert to mantain descending sorting order (kind of expensive)
        });

  
        private async Task UpdateDB(Model.Car car)
        {
            await dbService.SaveCarAsync(car);
        }

        /// <summary>
        /// Data is loaded from the DB, when the UI is being shown
        /// </summary>
        public ICommand InitCmd => new ICommandBase(async (Object commandPara) =>
        {
            Cars = new ObservableCollection<Model.Car>((await dbService.GetCarsAsync()).OrderByDescending(x => x.ID));

        });
        
    }
}
