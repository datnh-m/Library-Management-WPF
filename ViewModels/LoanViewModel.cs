using Microsoft.EntityFrameworkCore;
using Project_Prn212.Dao;
using Project_Prn212.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Project_Prn212.ViewModels
{
    public class LoanViewModel : BaseViewModel
    {
        private ObservableCollection<Loan> _loans;
        public ObservableCollection<Loan> Loans
        {
            get => _loans;
            set { _loans = value; OnPropertyChanged(); }
        }

        private Loan _selectedLoan;
        public Loan SelectedLoan
        {
            get => _selectedLoan;
            set
            {
                _selectedLoan = value;
                OnPropertyChanged();
                if (SelectedLoan != null)
                {
                    LoanId = SelectedLoan.LoanId.ToString();
                    CustomerId = SelectedLoan.CustomerId.ToString();
                    BookId = SelectedLoan.BookId.ToString();
                    LoanDate = SelectedLoan.LoanDate;
                    ReturnDate = SelectedLoan.ReturnDate;
                }
            }
        }

        private string _loanId;
        public string LoanId
        {
            get => _loanId;
            set { _loanId = value; OnPropertyChanged(); }
        }

        private string _customerId;
        public string CustomerId
        {
            get => _customerId;
            set { _customerId = value; OnPropertyChanged(); }
        }

        private string _bookId;
        public string BookId
        {
            get => _bookId;
            set { _bookId = value; OnPropertyChanged(); }
        }

        private DateTime? _loanDate;
        public DateTime? LoanDate
        {
            get => _loanDate;
            set { _loanDate = value; OnPropertyChanged(); }
        }

        private DateTime? _returnDate;
        public DateTime? ReturnDate
        {
            get => _returnDate;
            set { _returnDate = value; OnPropertyChanged(); }
        }
        public ICommand AddLoanCommand { get; }
        public ICommand UpdateLoanCommand { get; }
        public ICommand DeleteLoanCommand { get; }

        public LoanViewModel()
        {
            LoadLoans();
            AddLoanCommand = new RelayCommand<object>((_) => SelectedLoan == null, AddLoan);
            UpdateLoanCommand = new RelayCommand<object>(CanExecute, UpdateLoan);
            DeleteLoanCommand = new RelayCommand<object>(CanExecute, DeleteLoan);
        }

        private void LoadLoans()
        {
            using (var context = new LibraryDbContext())
            {
                
                Loans = new ObservableCollection<Loan>(context.Loans.Include(l => l.Customer).Include(l => l.Book).ToList());
            }
        }

        private bool CanExecute(object parameter) => SelectedLoan != null;

        private void AddLoan(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (CustomerId == null || BookId == null || !LoanDate.HasValue  || !ReturnDate.HasValue)
                {
                    MessageBox.Show("Please provide all loan details before adding.");
                    return;
                }

                var newLoan = new Loan
                {
                    CustomerId = int.Parse(CustomerId),
                    BookId = int.Parse(BookId),
                    LoanDate = LoanDate.Value,  // Sử dụng giá trị của LoanDate
                    ReturnDate = ReturnDate.Value // Sử dụng giá trị của ReturnDate
                };

                context.Loans.Add(newLoan);
                context.SaveChanges();
                Refresh();
                LoadLoans();
            }
        }

        private void UpdateLoan(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (CustomerId == null || BookId == null || !LoanDate.HasValue || !ReturnDate.HasValue)
                {
                    MessageBox.Show("Please provide all loan details before adding.");
                    return;
                }

                var newLoan = new Loan
                {
                    LoanId = int.Parse(LoanId),
                    CustomerId = int.Parse(CustomerId),
                    BookId = int.Parse(BookId),
                    LoanDate = LoanDate.Value,  // Sử dụng giá trị của LoanDate
                    ReturnDate = ReturnDate.Value // Sử dụng giá trị của ReturnDate
                };

                context.Loans.Update(newLoan);
                context.SaveChanges();
                Refresh();
                LoadLoans();
            }
        }
        

        private void DeleteLoan(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (SelectedLoan == null)
                {
                    MessageBox.Show("Please select a loan to delete.");
                    return;
                }

                context.Loans.Remove(SelectedLoan);
                context.SaveChanges();
                Refresh();
                LoadLoans();
            }
        }

        private void Refresh()
        {
            LoanId = null;
            CustomerId = null;
            BookId = null;
            LoanDate = null;
            ReturnDate = null;
        }
    }
}
