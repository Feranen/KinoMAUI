using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace Kino.Models
{
    public class Reservation
    {
        public string fullName { get; private set; } = "";
        public string film { get; private set; } = "";
        public double TicketAmount { get; private set; }
        public List<Snacks> classSnackList { get; private set; }
        public decimal SnackPrice { get; private set; }
        public decimal Finalprice { get; private set; }
        

        public Reservation(string fullName, string film, double ticketAmount, List<Snacks> classSnackList, decimal snackPrice, decimal finalprice)
        {
            this.fullName = fullName;
            this.film = film;
            TicketAmount = ticketAmount;
            this.classSnackList = classSnackList;
            SnackPrice = snackPrice;
            Finalprice = finalprice;
        }
    }
}
