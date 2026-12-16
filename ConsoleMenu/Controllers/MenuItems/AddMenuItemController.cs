using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu.Controllers.MenuItems
{
    internal class AddMenuItemController
    {
        IMenuItemRepository _menuItemRepository;
        public MenuItem MenuItem { get; set; }
        public Beverage Beverage { get; set; }
        public AddMenuItemController(string name, double price, string description, MenuType menuType, IMenuItemRepository menuItemRepository, bool isAlcoholic)
        {
            if (menuType == MenuType.DRIKKEVARER)
            {
                MenuItem = new Beverage(name, price, description, menuType, isAlcoholic);
            }
            else
            {
                MenuItem = new MenuItem(name, price, description, menuType);
            }
            
            _menuItemRepository = menuItemRepository;
        }

        public void AddMenuItem()
        {
            _menuItemRepository.AddMenuItem(MenuItem);
        }


    }
}
