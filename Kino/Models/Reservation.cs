using System;
using System.Collections.Generic;
using System.Text;

namespace Kino.Models
{
    public class Reservation
    {
        public string fullName { get; set; } = "";
        public string film { get; set; } = "";
        public string Id { get; set; }
        public List<Snacks> classSnackList = new List<Snacks>();
    }
}
