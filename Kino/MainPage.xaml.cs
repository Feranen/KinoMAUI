using Kino.Models;
using System.Collections.ObjectModel;

namespace Kino
{
    public partial class MainPage : ContentPage
    {
        ObservableCollection<Snacks> snacksCollectionList = [];
        List<Snacks> snackList = new List<Snacks>();
        decimal fullPrice = 0m;
        public MainPage()
        {
            InitializeComponent();
            SnacksCollection.ItemsSource = snacksCollectionList;

            // Add snack options
            Snacks cola = new Snacks("Cola (0.75l)", 10m);
            Snacks water = new Snacks("Water (0.75l)", 2.87m);
            Snacks lays = new Snacks("Lays", 8.99m);

            
            snackList.Add(cola);
            snackList.Add(water);
            snackList.Add(lays);

            var fetchedSnackList = new List<string>();
            foreach (var item in snackList)
            {
                fetchedSnackList.Add($"{item.Name}  {item.Price} zł");
            }

            Picker picker = new Picker { Title = "Select a snack" };
            SelectedSnackPicker.ItemsSource = fetchedSnackList;
        }

        private string selectedSnack { get; set; } = "";
        //private void OnSnackSelect(object sender, EventArgs e)
        //{
        //    var picker = (Picker)sender;
        //    int selectedIndex = picker.SelectedIndex;

        //    if (selectedIndex != -1)
        //    {
        //        //snacks.Add((string)picker.ItemsSource[selectedIndex]);

        //    }
        //}
        private void OnAddSnack(object? sender, EventArgs e)
        {
            //if (!string.IsNullOrWhiteSpace(selectedSnack))
            //{
            //    snacksCollectionList.Add(selectedSnack);
            //}
            int selectedSnackIndex = SelectedSnackPicker.SelectedIndex;
            if (SelectedSnackPicker.SelectedIndex != -1) 
            {
                Snacks snak = snackList[selectedSnackIndex];
                snacksCollectionList.Add(snak);
                fullPrice = fullPrice + snak.Price;
                finalPriceForSnacks.Text = $"Price for snacks: {fullPrice.ToString()} zł";
            }

            //if (SelectedSnackPicker.SelectedItem is Snacks selectedItem){
            //    snacksCollectionList.Add(selectedItem);}
            //fdg.Text = SelectedSnackPicker.SelectedItem.ToString();

        }


        private void StudentDiscount(object? sender, EventArgs e)
        {
            
        }
        private void OnCheckout(object? sender, EventArgs e)
        {
            string fullname = FullName.Text;
            string selectedFilm = (string)FilmPicker.SelectedItem;
            double ticketAmount = TicketAmount.Value;
            decimal fullPriceForSnacks = fullPrice;
        }
    }
}
