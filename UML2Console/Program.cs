using PizzaLibrary.Models;
using PizzaLibrary.Services;

CustomerRepository customerRepo = new CustomerRepository();
MenuItemRepository menuRepo = new MenuItemRepository();
VIPCustomer vipCustomer = new VIPCustomer("John Doe", "12345678", "123 Main St", "Roskilde", true, 10);
Beverage beverage = new Beverage("Coca Cola", 25, "Sodavand", MenuType.DRIKKEVARER, false);
//  Tjekker om kunde bliver fjerenet fra dictionary
//customerRepo.PrintAllCustomers();
//customerRepo.RemoveCustomer("15151515");
//customerRepo.PrintAllCustomers();

//  Viser alle klubmedlemmer
customerRepo.GetAllClubMembers();

//  Viser alle kunder med adresse i roskilde
customerRepo.GetAllCustomersWithAddress();

//  Viser alle menuitems af en bestemt type
//var pizzasByType = menuRepo.GetMenuItemsByType(MenuType.PIZZECLASSSICHE);
//foreach (MenuItem item in pizzasByType)
//{
//    Console.WriteLine(item);
//}

//  Viser den dyreste menuitem af en bestemt type
//Console.WriteLine(menuRepo.GetExpensiveMenuItem(MenuType.PIZZECLASSSICHE));

//  Viser den dyreste pizza
//Console.WriteLine(menuRepo.GetExpensivePizza());

//  Viser hele menuen
//menuRepo.PrintFullMenu();


