using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace pr7_trpo_v10_khokhlov.Models
{
    public class CafeOrder : INotifyPropertyChanged
    {
        private string dishName = "";
        private decimal unitPrice;
        private int quantity;
        private decimal servicePercent;
        public string DishName
        {
            get => dishName;
            set
            {
                dishName = value;
                OnPropertyChanged();
            }
        }
        public decimal UnitPrice
        {
            get => unitPrice;
            set
            {
                unitPrice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPrice));
            }
        }
        public int Quantity
        {
            get => quantity;
            set
            {
                quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPrice));
            }
        }
        public decimal ServicePercent
        {
            get => servicePercent;
            set
            {
                servicePercent = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPrice));
            }
        }
        public decimal TotalPrice
        {
            get
            {
                decimal subtotal = UnitPrice * Quantity;
                return subtotal * (1 + ServicePercent);
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
