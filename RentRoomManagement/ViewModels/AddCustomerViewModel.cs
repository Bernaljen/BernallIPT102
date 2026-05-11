using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using RentRoomManagement.Commands;

namespace RentRoomManagement.ViewModels
{
    public class AddCustomerViewModel : BaseViewModel
    {
        private readonly ICustomerService _service;
        private readonly MainViewModel _mainViewModel;

        public string CustomerName { get; set; }

        public string ContactNumber { get; set; }

        public int RoomNumber { get; set; }

        public string RoomType { get; set; }

        public RelayCommand SaveCommand { get; }

        public RelayCommand BackCommand { get; }

        public AddCustomerViewModel(
            ICustomerService service,
            MainViewModel mainViewModel)
        {
            _service = service;
            _mainViewModel = mainViewModel;

            SaveCommand =
                new RelayCommand(_ => Save());

            BackCommand =
                new RelayCommand(_ =>
                    _mainViewModel.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var customer = new Customer
            {
                CustomerName = CustomerName,
                ContactNumber = ContactNumber,
                RoomNumber = RoomNumber,
                RoomType = RoomType
            };

            _service.CreateCustomer(customer);

            _mainViewModel.OpenHomeCommand.Execute(null);
        }
    }
}