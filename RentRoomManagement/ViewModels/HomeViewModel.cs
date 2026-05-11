using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using RentRoomManagement.Commands;
using System.Collections.ObjectModel;

namespace RentRoomManagement.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly ICustomerService _service;
        private readonly MainViewModel _mainViewModel;

        public ObservableCollection<Customer> Customers { get; set; }

        public Customer SelectedCustomer { get; set; }

        public string SearchText { get; set; }

        public RelayCommand SearchCommand { get; }

        public RelayCommand DeleteCommand { get; }

        public RelayCommand UpdateCommand { get; }

        public RelayCommand OpenAddCustomerCommand { get; }

        public HomeViewModel(
            ICustomerService service,
            MainViewModel mainViewModel)
        {
            _service = service;
            _mainViewModel = mainViewModel;

            Customers = new ObservableCollection<Customer>(
                _service.GetCustomers());

            SearchCommand =
                new RelayCommand(_ => Search());

            DeleteCommand =
                new RelayCommand(_ => Delete());

            UpdateCommand =
                new RelayCommand(_ => Update());

            OpenAddCustomerCommand =
                new RelayCommand(_ =>
                    _mainViewModel.OpenAddCustomerCommand.Execute(null));
        }

        private void Search()
        {
            var result =
                _service.SearchCustomers(SearchText);

            Customers.Clear();

            foreach (var customer in result)
            {
                Customers.Add(customer);
            }
        }

        private void Delete()
        {
            if (SelectedCustomer == null)
                return;

            _service.RemoveCustomer(SelectedCustomer.CustomerId);

            Customers.Remove(SelectedCustomer);
        }

        private void Update()
        {
            if (SelectedCustomer == null)
                return;

            _service.EditCustomer(SelectedCustomer);
        }
    }
}   