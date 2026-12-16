using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;
using ConsoleMenu.Menu;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu.Controllers.Customers
{
    public class AddCustomerController
    {
        public double vipDiscount = 0;
        public bool isVipCustomer;
        ICustomerRepository _customerRepository;
        public Customer Customer { get; set; }
        public VIPCustomer VIPCustomer { get; set; }
        public AddCustomerController(string name, string mobile, string address, string city, bool clubMember, ICustomerRepository customerRepository,double vipDiscount, bool isVip)
        {
            if (isVip)
            {
                Customer = new VIPCustomer(name, mobile, address, city, clubMember,vipDiscount);
            }
            else
            {
                Customer = new Customer(name, mobile, address, city, clubMember);
            }
            _customerRepository = customerRepository;
        }

        public void AddCustomer()
        {
            _customerRepository.AddCustomer(Customer);
        }


    }


}
