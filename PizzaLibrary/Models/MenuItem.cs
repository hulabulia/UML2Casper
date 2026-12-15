using System;
using System.Collections.Generic;
using System.Text;
using PizzaLibrary.Interfaces;
namespace PizzaLibrary.Models
{
    public class MenuItem : IMenuItem
    {
        public static int _nextNo = 1;
        public string Name { get; set; }
        public int No { get; }
        public double Price { get; set; }
        public string Description { get; set; }
        public MenuType TheMenuType { get; set; }

        public MenuItem(string name, double price, string description, MenuType menuType)
        {
            No = _nextNo++;
            Name = name;
            Description = description;
            Price = price;
            TheMenuType = menuType;
        }
        public override string ToString()
        {
            return $"No: {No}, Name: {Name}, Price: {Price}, Description: {Description}, MenuType: {TheMenuType}";
        }
    }
}
