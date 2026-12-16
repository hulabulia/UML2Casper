using System;
using System.Collections.Generic;
using System.Text;
using PizzaLibrary.Interfaces;
namespace PizzaLibrary.Models
{
    public class VIPCustomer : Customer
    {
        public double Discount { get; set; }

        public VIPCustomer(string name, string mobile, string address, string city, bool clubMember, double discount) : base(name, mobile, address, city, clubMember)
        {
            Discount = discount;
        }

        public override string ToString()
        {
            return $"Id: {Id}, Navn: {Name}, Tlf: {Mobile}, Addresse: {Address} {City}, Klubmedlem: {ClubMember}, Rabat: {Discount}%";
        }
    }
}
