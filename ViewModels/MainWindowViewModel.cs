using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using mvvm_api_client.Models;
using mvvm_api_client.Services;

namespace mvvm_api_client.ViewModels
{
    partial class MainWindowViewModel : ObservableObject
    {
        private readonly JokeService _service = new JokeService();

        public ObservableCollection<string> Categories { get; } =
            new ObservableCollection<string>
            {
            "Any", "Programming", "Misc", "Dark", "Pun", "Spooky", "Christmas"
            };
        [ObservableProperty]
        private string _selectedCategory = "Any";

        [ObservableProperty]
        private Joke _currentJoke;


        [RelayCommand]
        private async Task LoadJoke()
        {
            CurrentJoke = await _service.searchJokes(SelectedCategory);
        }
    }
}