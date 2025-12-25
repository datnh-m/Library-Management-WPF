using Microsoft.EntityFrameworkCore;
using Project_Prn212.Dao;
using Project_Prn212.Models;
using Project_Prn212.View;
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
 
        public class ReservationViewModel : BaseViewModel
        {
            private ObservableCollection<Reservation> _reservations;
            public ObservableCollection<Reservation> Reservations
            {
                get => _reservations;
                set { _reservations = value; OnPropertyChanged(); }
            }
        private Reservation _selectedReservation;
        public Reservation SelectedReservation
        {
            get => _selectedReservation;
            set
            {
                _selectedReservation = value;
                OnPropertyChanged();
                if (SelectedReservation != null)
                {
                    ReservationId = SelectedReservation.ReservationId.ToString();
                    CustomerId = SelectedReservation.CustomerId.ToString();
                    BookId = SelectedReservation.BookId.ToString();
                    ReservationDate = SelectedReservation.ReservationDate;
                    PickupDate = SelectedReservation.PickupDate;
                }
            }
        }

        private string _reservationId;
        public string ReservationId
        {
            get => _reservationId;
            set { _reservationId = value; OnPropertyChanged(); }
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

        private DateTime? _reservationDate;
        public DateTime? ReservationDate
        {
            get => _reservationDate;
            set { _reservationDate = value; OnPropertyChanged(); }
        }

        private DateTime? _pickupDate;
        public DateTime? PickupDate
        {
            get => _pickupDate;
            set { _pickupDate = value; OnPropertyChanged(); }
        }
        public ICommand AddReservationCommand { get; }
            public ICommand UpdateReservationCommand { get; }
            public ICommand DeleteReservationCommand { get; }

            public ReservationViewModel()
            {
                LoadReservations();
                    AddReservationCommand = new RelayCommand<object>((_) => SelectedReservation == null, AddReservation);
                    UpdateReservationCommand = new RelayCommand<object>(CanExecute, UpdateReservation);
                     DeleteReservationCommand = new RelayCommand<object>(CanExecute, DeleteReservation);
            }

            private void LoadReservations()
            {
                using (var context = new LibraryDbContext())
                {
                Reservations = new ObservableCollection<Reservation>(context.Reservations.Include(r => r.Customer).Include(r => r.Book).ToList());
            }
            }

            private bool CanExecute(object parameter) => SelectedReservation != null;

        private void AddReservation(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if ( string.IsNullOrEmpty(CustomerId) || string.IsNullOrEmpty(BookId) ||
                   !ReservationDate.HasValue || !PickupDate.HasValue)
                {
                    MessageBox.Show("Please provide all reservation details before adding.");
                    return;
                }

                var newReservation = new Reservation
                {
                    CustomerId = int.Parse(CustomerId),
                    BookId = int.Parse(BookId),
                    ReservationDate = ReservationDate.Value,
                    PickupDate = PickupDate.Value
                };

                context.Reservations.Add(newReservation);
                context.SaveChanges();
                Refresh();
                LoadReservations();
            }
        }

        private void UpdateReservation(object parameter)
        {
            using (var context = new LibraryDbContext())
            {

                if (string.IsNullOrEmpty(CustomerId) || string.IsNullOrEmpty(BookId)
                    || !ReservationDate.HasValue || !PickupDate.HasValue)
                {
                    MessageBox.Show("Please provide all reservation details before adding.");
                    return;
                }


                var reservationToUpdate = new Reservation
                {
                    ReservationId = int.Parse(ReservationId),
                    CustomerId = int.Parse(CustomerId),
                    BookId = int.Parse(BookId),
                    ReservationDate = ReservationDate.Value,
                    PickupDate = PickupDate.Value
                };

                context.Reservations.Update(reservationToUpdate);
                context.SaveChanges();
                Refresh();
                LoadReservations();
            }
        }

        private void DeleteReservation(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (SelectedReservation == null)
                {
                    MessageBox.Show("Please select a reservation to delete.");
                    return;
                }

                context.Reservations.Remove(SelectedReservation);
                context.SaveChanges();
                Refresh();
                LoadReservations();
            }
        }

        private void Refresh()
        {
            ReservationId = null;
            CustomerId = null;
            BookId = null;
            ReservationDate = null;
            PickupDate = null;
        }
    }
}

