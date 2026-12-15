using PizzaLibrary.Models;
using PizzaLibrary.Services;

CustomerRepository customerRepo = new CustomerRepository();
MenuItemRepository menuRepo = new MenuItemRepository();

customerRepo.PrintAllCustomers();

customerRepo.RemoveCustomer("15151515");

customerRepo.PrintAllCustomers();