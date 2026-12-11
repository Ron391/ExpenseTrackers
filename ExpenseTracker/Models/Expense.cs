using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace ExpenseTracker.Models
{
    public class Expense : INotifyPropertyChanged
    {
        private string _description = "";
        private decimal _amount;
        private string _category = "Other";
        private DateTime _date = DateTime.Today;

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        // decimal, not double: decimal is made for money (no 0.1 + 0.2 != 0.3).
        public decimal Amount
        {
            get => _amount;
            set { _amount = value; OnPropertyChanged(); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        public DateTime Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

}
