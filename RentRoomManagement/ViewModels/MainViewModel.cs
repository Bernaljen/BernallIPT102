using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Framework.Services;
using RentRoomManagement.Commands;

namespace RentRoomManagement.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand OpenHomeCommand { get; }

        public RelayCommand OpenAddCustomerCommand { get; }

        private readonly ICustomerService _customerService;

        public MainViewModel(ICustomerService customerService)
        {
            _customerService = customerService;

            OpenHomeCommand =
                new RelayCommand(_ => OpenHome());

            OpenAddCustomerCommand =
                new RelayCommand(_ => OpenAddCustomer());

            OpenHome();
        }

        private void OpenHome()
        {
            CurrentView =
                new HomeViewModel(_customerService, this);
        }

        private void OpenAddCustomer()
        {
            CurrentView =
                new AddCustomerViewModel(_customerService, this);
        }
    }
}