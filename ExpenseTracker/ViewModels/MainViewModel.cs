using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Data;
using System.Windows.Input;
using ExpenseTracker.Commands;
using ExpenseTracker.Models;

namespace ExpenseTracker.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private const string FileName = "expenses.json";
        private string _newDescription = "";
        private string _newAmount = "";
        private string _newCategory = "Food";
        private string _selectedCategoryFilter = "All";

        public MainViewModel()
        {
            Expenses = new ObservableCollection<Expense>();

            // The filtered list the ListView actually shows.
            FilteredExpenses = CollectionViewSource.GetDefaultView(Expenses);
            FilteredExpenses.Filter = expense =>
                SelectedCategoryFilter == "All"
                || (expense as Expense)?.Category == SelectedCategoryFilter;

            AddExpenseCommand = new RelayCommand(AddExpense, CanAddExpense);
            DeleteExpenseCommand = new RelayCommand<Expense>(expense =>
            {
                if (expense is null) return;
                Expenses.Remove(expense);
                Save();
            });

            // A calculated property only refreshes when PropertyChanged is raised
            // for it, so raise it whenever the collection changes.
            Expenses.CollectionChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(MonthlyTotal));
                OnPropertyChanged(nameof(CategorySummary));
                FilteredExpenses.Refresh();
            };

            Load();
        }

        public ObservableCollection<Expense> Expenses { get; }
        public ICollectionView FilteredExpenses { get; }

        public string[] Categories { get; } = { "Food", "Transport", "Bills", "Fun", "Other" };
        public string[] CategoryFilters { get; } = { "All", "Food", "Transport", "Bills", "Fun", "Other" };

        public string NewDescription
        {
            get => _newDescription;
            set { _newDescription = value; OnPropertyChanged(); }
        }

        // Kept as text so a half-typed amount ("4.") doesn't break binding.
        // It is parsed to decimal only when Add is pressed.
        public string NewAmount
        {
            get => _newAmount;
            set { _newAmount = value; OnPropertyChanged(); }
        }

        public string NewCategory
        {
            get => _newCategory;
            set { _newCategory = value; OnPropertyChanged(); }
        }

        public string SelectedCategoryFilter
        {
            get => _selectedCategoryFilter;
            set
            {
                _selectedCategoryFilter = value;
                OnPropertyChanged();
                FilteredExpenses.Refresh();
            }
        }

        public decimal MonthlyTotal
        => Expenses
            .Where(e => e.Date.Month == DateTime.Today.Month
                     && e.Date.Year == DateTime.Today.Year)
            .Sum(e => e.Amount);

        public string CategorySummary
        {
            get
            {
                var parts = Expenses
                    .GroupBy(e => e.Category)
                    .OrderByDescending(g => g.Sum(e => e.Amount))
                    .Select(g => $"{g.Key}: {g.Sum(e => e.Amount):C}");
                return string.Join("  •  ", parts);
            }
        }

        public ICommand AddExpenseCommand { get; }
        public ICommand DeleteExpenseCommand { get; }

        private bool CanAddExpense()
        => !string.IsNullOrWhiteSpace(NewDescription)
        && decimal.TryParse(NewAmount, out var amount)
        && amount > 0;

        private void AddExpense()
        {
            if (!CanAddExpense()) return;

            Expenses.Add(new Expense
            {
                Description = NewDescription.Trim(),
                Amount = decimal.Parse(NewAmount),
                Category = NewCategory,
                Date = DateTime.Today
            });

            NewDescription = "";
            NewAmount = "";
            Save();
        }

        public void Save()
        {
            var json = JsonSerializer.Serialize(Expenses);
            File.WriteAllText(FileName, json);
        }

        public void Load()
        {
            if (!File.Exists(FileName)) return;

            var json = File.ReadAllText(FileName);
            var items = JsonSerializer.Deserialize<List<Expense>>(json);
            if (items is null) return;

            foreach (var item in items) Expenses.Add(item);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
