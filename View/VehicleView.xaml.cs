using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfSQLiteNetPCL.ViewModel;

namespace WpfSQLiteNetPCL.View
{
    /// <summary>
    /// Interaction logic for VehicleView.xaml
    /// </summary>
    public partial class VehicleView : Window
    {
        private VehicleViewModel vm = null;
        public VehicleView()
        {
            InitializeComponent();
            vm = new ViewModel.VehicleViewModel();
            this.DataContext = vm;
        }

        bool _shown;

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);

            if (_shown)
                return;

            _shown = true;

            vm.InitCmd.Execute(null);


        }
    }
}