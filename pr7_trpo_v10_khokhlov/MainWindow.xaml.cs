using pr7_trpo_v10_khokhlov.Models;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr7_trpo_v10_khokhlov
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CafeOrder order = new CafeOrder
            {
                DishName = "Паста Карбонара",
                UnitPrice = 450m,
                Quantity = 2,
                ServicePercent = 0.10m
            };
            DataContext = order;
        }
    }
}
