namespace Kino
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("TicketPage", typeof(TicketPage));
        }
    }
}
