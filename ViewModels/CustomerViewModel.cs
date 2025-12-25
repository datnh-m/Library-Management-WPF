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
    public class CustomerViewModel : BaseViewModel
    {
        private ObservableCollection<Customer> _customers;
        public ObservableCollection<Customer> Customers
        {
            get => _customers;
            set { _customers = value; OnPropertyChanged(); }
        }

        private Customer _selectedCustomer;
        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                _selectedCustomer = value;
                OnPropertyChanged();
                if (SelectedCustomer != null)
                {
                    CustomerId = SelectedCustomer.CustomerId.ToString();
                    FirstName = SelectedCustomer.FirstName;
                    LastName = SelectedCustomer.LastName;
                    Email = SelectedCustomer.Email;
                    Phone = SelectedCustomer.Phone;
                }
            }
        }

        private string _customerId;
        public string CustomerId
        {
            get => _customerId;
            set { _customerId = value; OnPropertyChanged(); }
        }

        private string _firstName;
        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        private string _phone;
        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(); }
        }

        public ICommand AddCustomerCommand { get; }
        public ICommand UpdateCustomerCommand { get; }
        public ICommand DeleteCustomerCommand { get; }

        public CustomerViewModel()
        {
            LoadCustomers();
            AddCustomerCommand = new RelayCommand<object>((_) => SelectedCustomer == null, AddCustomer);

            UpdateCustomerCommand = new RelayCommand<object>(CanExecute, UpdateCustomer);
            DeleteCustomerCommand = new RelayCommand<object>(CanExecute, DeleteCustomer);
        }

        private void LoadCustomers()
        {
            using (var context = new LibraryDbContext())
            {
                Customers = new ObservableCollection<Customer>(context.Customers.ToList());
            }
        }

        private bool CanExecute(object parameter) => SelectedCustomer != null;

        private void AddCustomer(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Phone))
                {
                    MessageBox.Show("Please provide all customer details before adding.");
                    return;
                }

                var newCustomer = new Customer
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    Email = Email,
                    Phone = Phone
                };

                context.Customers.Add(newCustomer);
                context.SaveChanges();
                Refresh();
                LoadCustomers();
            }
        }

        private void UpdateCustomer(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (string.IsNullOrEmpty(CustomerId) || string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Phone))
                {
                    MessageBox.Show("Please provide all customer details before updating.");
                    return;
                }

                var customerToUpdate = new Customer
                {
                    CustomerId = int.Parse(CustomerId),
                    FirstName = FirstName,
                    LastName = LastName,
                    Email = Email,
                    Phone = Phone
                };

                context.Customers.Update(customerToUpdate);
                context.SaveChanges();
                Refresh();
                LoadCustomers();
            }
        }

        private void DeleteCustomer(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (SelectedCustomer == null)
                {
                    MessageBox.Show("Please select a customer to delete.");
                    return;
                }

                context.Customers.Remove(SelectedCustomer);
                context.SaveChanges();
                Refresh();
                LoadCustomers();
            }
        }

        private void Refresh()
        {
            CustomerId = null;
            FirstName = null;
            LastName = null;
            Email = null;
            Phone = null;
        }
    }
}
