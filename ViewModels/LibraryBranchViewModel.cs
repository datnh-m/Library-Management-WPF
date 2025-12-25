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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Project_Prn212.ViewModels
{
    public class LibraryBranchViewModel : BaseViewModel
    {
        private ObservableCollection<LibraryBranch> _branches;
        public ObservableCollection<LibraryBranch> Branches
        {
            get => _branches;
            set { _branches = value; OnPropertyChanged(); }
        }
        private LibraryBranch _selectedBranch;
        public LibraryBranch SelectedBranch
        {
            get => _selectedBranch;
            set
            {
                _selectedBranch = value;
                OnPropertyChanged();
                if (SelectedBranch != null)
                {
                    BranchId = SelectedBranch.BranchId.ToString();
                    BranchName = SelectedBranch.BranchName;
                    Address = SelectedBranch.Address;
                    Phone = SelectedBranch.Phone;
                }
            }
        }

        private string _branchId;
        public string BranchId
        {
            get => _branchId;
            set { _branchId = value; OnPropertyChanged(); }
        }

        private string _branchName;
        public string BranchName
        {
            get => _branchName;
            set { _branchName = value; OnPropertyChanged(); }
        }

        private string _address;
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(); }
        }

        private string _phone;
        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(); }
        }

        public ICommand AddBranchCommand { get; }
        public ICommand UpdateBranchCommand { get; }
        public ICommand DeleteBranchCommand { get; }

        public LibraryBranchViewModel()
        {
            LoadBranches();
            AddBranchCommand = new RelayCommand<object>((_) => SelectedBranch == null, AddBranch);

            UpdateBranchCommand = new RelayCommand<object>(CanExecute, UpdateBranch);
            DeleteBranchCommand = new RelayCommand<object>(CanExecute, DeleteBranch);
        }

        private void LoadBranches()
        {
            using (var context = new LibraryDbContext())
            {
                Branches = new ObservableCollection<LibraryBranch>(context.LibraryBranches.ToList());
            }
        }

        private bool CanExecute(object parameter) => SelectedBranch != null;

        private void AddBranch(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (string.IsNullOrEmpty(BranchName) || string.IsNullOrEmpty(Address) || string.IsNullOrEmpty(Phone))
                {
                    MessageBox.Show("Please provide all branch details before adding.");
                    return;
                }

                var newBranch = new LibraryBranch
                {
                    BranchName = BranchName,
                    Address = Address,
                    Phone = Phone
                };

                context.LibraryBranches.Add(newBranch);
                context.SaveChanges();
                Refresh();
                LoadBranches();
            }
        }

        private void UpdateBranch(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (string.IsNullOrEmpty(BranchId) || string.IsNullOrEmpty(BranchName) || string.IsNullOrEmpty(Address) || string.IsNullOrEmpty(Phone))
                {
                    MessageBox.Show("Please provide all branch details before updating.");
                    return;
                }

                var branchToUpdate = new LibraryBranch
                {
                    BranchId = int.Parse(BranchId),
                    BranchName = BranchName,
                    Address = Address,
                    Phone = Phone
                };

                context.LibraryBranches.Update(branchToUpdate);
                context.SaveChanges();
                Refresh();
                LoadBranches();
            }
        }

        private void DeleteBranch(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (SelectedBranch == null)
                {
                    MessageBox.Show("Please select a branch to delete.");
                    return;
                }

                context.LibraryBranches.Remove(SelectedBranch);
                context.SaveChanges();
                Refresh();
                LoadBranches();
            }
        }

        private void Refresh()
        {
            BranchId = null;
            BranchName = null;
            Address = null;
            Phone = null;
        }
    }
}
