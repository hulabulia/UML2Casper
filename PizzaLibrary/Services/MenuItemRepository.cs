using System;
using System.Collections.Generic;
using System.Text;
using PizzaLibrary.Data;
using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;

namespace PizzaLibrary.Services
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private List<MenuItem> _menuItems;
        public MenuItemRepository()
        {
            _menuItems = new List<MenuItem>(MockData.MenuItemData);
        }
        public int Count
        {
            get { return _menuItems.Count; }
        }
        public List<MenuItem> GetAll()
        {
            return _menuItems;
        }
        public void AddMenuItem(MenuItem menuItem)
        {
            _menuItems.Add(menuItem);
        }
        public MenuItem? GetMenuItemByNo(int no)
        {
            foreach (var menuItem in _menuItems)
            {
                if (menuItem.No == no)
                {
                    return menuItem;
                }
            }

            return null;
        }
        public void RemoveMenuItem(int no)
        {
            MenuItem menuItem = GetMenuItemByNo(no);
            if (menuItem != null)
            {
                _menuItems.Remove(menuItem);
            }
        }
        public void PrintAllMenuItems()
        {
            foreach (MenuItem menuItem in _menuItems)
            {
                Console.WriteLine(menuItem);
            }
        }
        public List<MenuItem> GetMenuItemsByType(MenuType menuType)
        {
            List<MenuItem> result = new List<MenuItem>();
            foreach (MenuItem menuItem in _menuItems)
            {
                if (menuItem.TheMenuType == menuType)
                {
                    result.Add(menuItem);
                }
            }
            return result;
        }
        public MenuItem? GetExpensiveMenuItem(MenuType menuType)
        {
            List<MenuItem> result = GetMenuItemsByType(menuType);
            MenuItem? expensiveMenuItem = null;
            foreach (MenuItem menuItem in result)
            {
                if (expensiveMenuItem == null || menuItem.Price > expensiveMenuItem.Price)
                {
                    expensiveMenuItem = menuItem;
                }
            }
            return expensiveMenuItem;
        }

        public MenuItem? GetExpensivePizza()
        {
            MenuItem? expensivePizza = null;
            foreach (MenuItem menuItem in _menuItems)
            {
                //tjekker om menuitem er en af de to pizzatyper i MenuType, man kunne nok også tjekke om menuitem container pizza i navnet
                if (menuItem.TheMenuType == MenuType.PIZZECLASSSICHE || menuItem.TheMenuType == MenuType.PIZZESPECIALI)
                {
                    if (expensivePizza == null || menuItem.Price > expensivePizza.Price)
                    {
                        expensivePizza = menuItem;
                    }
                }
            }
            return expensivePizza;
        }
        public void PrintFullMenu()
        {
            foreach (MenuType type in Enum.GetValues(typeof(MenuType)))
            {
                Console.WriteLine();
                Console.WriteLine($"Menu Type: {type}");

                foreach (MenuItem menuItem in _menuItems)
                {
                    if (menuItem.TheMenuType == type)
                    {
                        Console.WriteLine(menuItem);
                    }
                }
            }
        }
    }
}
