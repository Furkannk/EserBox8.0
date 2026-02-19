using EserBox.Core;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;


namespace EserBox.MVVM.ViewModel
{
    class MainViewModel : ObservableObject
    {

        public RelayCommand HomeViewCommand { get; set; }

        public RelayCommand DiscoveryViewCommand { get; set; }

        public HomeViewModel HomeVm { get; set; }

        public RelayCommand ExitCommand { get; }

        public DiscoveryViewModel DiscoveryVm { get; set; }

        private Object _CurrentView;

        public Object CurrentView
        {
            get { return _CurrentView; }
            set {
                _CurrentView = value;
                OnPropertyChanged();
            }
        }


        public MainViewModel()
        {
            HomeVm = new HomeViewModel();
            DiscoveryVm = new DiscoveryViewModel();

            CurrentView = HomeVm;

            HomeViewCommand = new RelayCommand(o => 
            {
                CurrentView = HomeVm;
            });

            DiscoveryViewCommand = new RelayCommand(o =>
            {
                CurrentView = DiscoveryVm;
            });

            ExitCommand = new RelayCommand(o =>
            {
                Application.Current.Shutdown();
            });


        }
    }
}
