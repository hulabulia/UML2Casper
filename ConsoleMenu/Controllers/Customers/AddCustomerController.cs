using System;
using System.Collections.Generic;
using System.Text;
using PizzaLibrary.Interfaces;

namespace UML2Console.Controllers.Customers
{
    public class ShowMenuItemController
    {
        private IMenuItemRepository _menuItemRepository;
        public ShowMenuItemController(IMenuItemRepository menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }

        public void ShowAllMenuItems()
        {
            _menuItemRepository.PrintAllMenuItems();
        }
    }

}
