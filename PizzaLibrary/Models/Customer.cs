using System;
using System.Collections.Generic;
using System.Text;
using PizzaLibrary.Interfaces;
namespace PizzaLibrary.Models
{
    public class Customer : ICustomer
    {
        private static int _nextId = 1;
        public string Address { get; set; }
        public bool ClubMember { get; set; }
        public int Id { get; }
        public string Mobile { get; set; }
        public string Name { get; set; }
        public string City { get; set; }


        public Customer(string name, string mobile, string address, string city, bool clubMember)
        {
            Id = _nextId++;
            Name = name;
            Mobile = mobile;
            Address = address;
            City = city;
            ClubMember = clubMember;
            
        }
        public override string ToString()
        {
            return $"Id: {Id}, Navn: {Name}, Tlf: {Mobile}, Addresse: {Address} {City}, ClubMember: {ClubMember}";
        }
    }
}
