using System.Collections.Generic;
using RPGSimulator.Decorator;

namespace RPGSimulator.Builder
{
    public class Hero
    {
        public string Name { get; set; }
        public string ClassName { get; set; }
        public int Health { get; set; }
        public int Strength { get; set; }
        public int Intelligence { get; set; }
        public int Dexterity { get; set; }

        public List<Weapon> Inventory { get; set; } = new List<Weapon>();
        public Weapon EquippedWeapon { get; set; }

        public void ShowStats()
        {
            System.Console.WriteLine($"Hero: {Name} | Class: {ClassName} | HP: {Health} | STR: {Strength} | INT: {Intelligence} | DEX: {Dexterity}");
        }
    }
}