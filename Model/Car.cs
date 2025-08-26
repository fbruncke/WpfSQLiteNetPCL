using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfSQLiteNetPCL.Model
{
    [Table("Cars")]
    class Car
    {
        private int? id = 0;

        [PrimaryKey, AutoIncrement]
        public int? ID
        {
            get { return id; }
            set { id = value; }
        }

        //[PrimaryKey, AutoIncrement]
        //public int? ID { get; set; }

        private string? brand;

		public string? Brand
		{
			get { return brand; }
			set { brand = value; }
		}

		private string? model;

		public string? Model
		{
			get { return model; }
			set { model = value; }
		}


	}
}
