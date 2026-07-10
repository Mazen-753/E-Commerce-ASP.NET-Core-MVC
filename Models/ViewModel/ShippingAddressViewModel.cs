using System;
using System.Collections.Generic;
using System.Text;

namespace Models.ViewModel
{
    public class ShippingAddressViewModel
    {
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
    }
}
