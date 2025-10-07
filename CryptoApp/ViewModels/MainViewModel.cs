using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using CryptoApp.Models;

namespace CryptoApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Coin> coins = new();

  
        [RelayCommand]
        public async Task LoadData()
        {
            using var http = new HttpClient();
            
            http.DefaultRequestHeaders.Add("User-Agent", "CryptoViewerApp/1.0");

            var json = await http.GetStringAsync(
                "https://api.coingecko.com/api/v3/coins/markets?vs_currency=usd&per_page=10&page=1");

            var result = JsonConvert.DeserializeObject<List<Coin>>(json);
            Coins = new ObservableCollection<Coin>(result ?? new List<Coin>());
        }
    }
}