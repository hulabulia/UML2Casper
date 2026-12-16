using ConsoleMenu.Controllers.Customers;
using ConsoleMenu.Controllers.MenuItems;
using PizzaLibrary.Models;
using PizzaLibrary.Services;


namespace ConsoleMenu.Menu
{
    public class UserMenu
    {
        private static string mainMenuChoices = "\t1.Vis menu\n\t2.Vis Kunder\n\t3.Tilføj Customer\n\t4.Tilføj Produkt\n\t5.Fjern Produkt\n\tQ.Afslut\n\n\tIndtast valg:";

        private CustomerRepository _customerRepository = new CustomerRepository();
        private MenuItemRepository _menuItemRepository = new MenuItemRepository();
        private static string ReadChoice(string choices)
        {
            Console.Clear();
            Console.Write(choices);
            string choice = Console.ReadLine();
            Console.Clear();
            return choice.ToLower();
        }
        public void ShowMenu()
        {
            string theChoice = ReadChoice(mainMenuChoices);
            while (theChoice != "q")
            {
                switch (theChoice)
                {
                    case "1":
                        Console.WriteLine("Valg 1");
                        ShowMenuItemController showMenuItemController = new ShowMenuItemController(_menuItemRepository);
                        showMenuItemController.ShowAllMenuItems();
                        Console.ReadLine();
                        break;
                    case "2":
                        Console.WriteLine("Valg 2");
                        _customerRepository.PrintAllCustomers();
                        Console.ReadLine();
                        break;
                    case "3":
                        Console.WriteLine("Valg 3");
                        Console.WriteLine("Indlæs navn:");
                        string name = Console.ReadLine();
                        Console.WriteLine("Indlæs mobil nr:");
                        string mobile = Console.ReadLine();
                        Console.WriteLine("Indlæs adresse:");
                        string address = Console.ReadLine();
                        Console.WriteLine("Vil du være clubmember y/n");
                        string clubMemberString = Console.ReadLine().ToLower();
                        bool isClubMember = (clubMemberString[0] == 'y') ? true : false;
                        Console.WriteLine("Indlæs by:");
                        string city = Console.ReadLine();
                        Console.WriteLine("Er kunde VIP kunde? y/n");
                        string vipMemberString = Console.ReadLine().ToLower();
                        double vipDiscount = 0;
                        bool isVip = (vipMemberString[0] == 'y') ? true : false;
                        if (vipMemberString == "y")
                        {
                            Console.WriteLine("Indlæs VIP rabat i procent mellem 1% og 25%: ");
                            vipDiscount = Convert.ToDouble(Console.ReadLine());
                        }

                        AddCustomerController addCustomerController = new AddCustomerController(name, mobile, address, city, isClubMember, _customerRepository, vipDiscount, isVip);
                        addCustomerController.AddCustomer();
                        break;
                    case "4":
                        Console.WriteLine("Valg 4");
                        Console.WriteLine("Indlæs produkt navn:");
                        string productName = Console.ReadLine();
                        Console.WriteLine("Indlæs produkt pris:");
                        double productPrice = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Indlæs produkt beskrivelse:");
                        string productDescription = Console.ReadLine();
                        Console.WriteLine("Indlæs menu type: ");
                        Console.WriteLine("1. Pizza Classiche");
                        Console.WriteLine("2. Pizza Speciali");
                        Console.WriteLine("3. Drikkevarer");
                        string menuTypeChoice = Console.ReadLine();
                        MenuType selectedMenuType;
                        bool isAlcoholic = false;
                        switch (menuTypeChoice)
                        {
                            case "1":
                                selectedMenuType = MenuType.PIZZECLASSSICHE;
                                break;
                            case "2":
                                selectedMenuType = MenuType.PIZZESPECIALI;
                                break;
                            case "3":
                                Console.WriteLine("Er drikken alkoholholdig? y/n");
                                string alcoholicChoice = Console.ReadLine();
                                if (alcoholicChoice == "y")
                                {
                                    isAlcoholic = true;
                                }
                                selectedMenuType = MenuType.DRIKKEVARER;
                                break;
                            default:
                                Console.WriteLine("Ugyldigt valg. Pizza tilføjet som Classiche.");
                                selectedMenuType = MenuType.PIZZECLASSSICHE;
                                break;
                        }
                        AddMenuItemController addMenuItemController = new AddMenuItemController(productName, productPrice, productDescription, selectedMenuType, _menuItemRepository, isAlcoholic);
                        addMenuItemController.AddMenuItem();
                        break;
                    case "5":
                        Console.WriteLine("Valg 5");
                        Console.WriteLine("Indlæs produkt nr. du vil fjerne:");
                        _menuItemRepository.RemoveMenuItem(Convert.ToInt32(Console.ReadLine()));
                        break;
                    default:
                        Console.WriteLine("Angiv et tal fra 1..5 eller q for afslut");
                        break;
                }
                theChoice = ReadChoice(mainMenuChoices);
            }
        }

    }

}
