using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaLibrary.Models
{
    public class Beverage : MenuItem
    {
        public bool Alcohol { get; set; }
        public Beverage(string name, double price, string description, MenuType menuType, bool alcohol) : base(name, price, description, menuType)
        {
            Alcohol = alcohol;
        }
        override public string ToString()
        {
            return $"No: {No}, Navn: {Name}, Pris: {Price}, Beskrivelse: {Description}, MenuType: {TheMenuType}, Alkohol: {Alcohol}";
        }
    }
}
