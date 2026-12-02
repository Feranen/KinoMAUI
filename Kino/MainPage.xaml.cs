using Kino.Models;
using System.Collections.ObjectModel;

namespace Kino
{
    public partial class MainPage : ContentPage
    {
        ObservableCollection<Snacks> snacksCollectionList = [];
        List<Snacks> snackList = new List<Snacks>();
        List<Snacks> snackClassSend = new List<Snacks>();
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
        decimal calculatedPrice = 0m;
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
                snackClassSend.Add(snak);

                fullPrice = fullPrice + snak.Price;
                if (isDiscount == true)
                {
                    calculatedPrice = fullPrice - (fullPrice * 0.20m);
                    finalprice = (fullPrice + 25) * 0.80m;
                }
                else
                {
                    calculatedPrice = fullPrice;
                    finalprice = (fullPrice + 25);
                }
                finalPriceForSnacks.Text = $"Price for snacks: {calculatedPrice.ToString()} zł";
                finalPriceForEverything.Text = $"Price for everything: {finalprice.ToString()} zł";
            }

            //if (SelectedSnackPicker.SelectedItem is Snacks selectedItem){
            //    snacksCollectionList.Add(selectedItem);}
            //fdg.Text = SelectedSnackPicker.SelectedItem.ToString();

        }


        bool isDiscount = false;
        decimal finalprice = 0m;
        private void StudentDiscount(object? sender, EventArgs e)
        {
            isDiscount = Student.IsToggled;
            if (isDiscount == true)
            {
                calculatedPrice = fullPrice - (fullPrice * 0.20m);
                finalprice = (fullPrice + 25) * 0.80m; 
            }
            else
            {
                calculatedPrice = fullPrice;
                finalprice = (fullPrice + 25);
            }
            finalPriceForSnacks.Text = $"Price for snacks: {calculatedPrice.ToString()} zł";
            finalPriceForEverything.Text = $"Price for everything: {finalprice.ToString()} zł";
        }
        private async void OnCheckout(object? sender, EventArgs e)
        {

            string fullname = FullName.Text;
            string selectedFilm = (string)FilmPicker.SelectedItem;
            double ticketAmount = TicketAmount.Value;
            decimal fullPriceForSnacks = finalprice;

            if (!string.IsNullOrWhiteSpace(fullname) && !string.IsNullOrWhiteSpace(selectedFilm))
            {
                Reservation reservation = new Reservation(fullname, selectedFilm, ticketAmount, snackClassSend, fullPriceForSnacks, finalprice);
                await Navigation.PushAsync(new TicketPage(reservation));
            }

        }
    }
}
