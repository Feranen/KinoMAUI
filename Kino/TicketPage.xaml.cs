using Kino.Models;
using System.Reflection.Metadata;

namespace Kino;

public partial class TicketPage : ContentPage
{
	public TicketPage(Reservation res)
	{
		InitializeComponent();
		BindingContext = res;
	}
    private async void Back(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}