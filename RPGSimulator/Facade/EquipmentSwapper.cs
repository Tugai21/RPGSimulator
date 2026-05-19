using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RPGSimulator.Builder;
using RPGSimulator.Decorator;

namespace RPGSimulator.Facade
{
    public class EquipmentSwapper
    {
        public void Swap(Hero hero, Weapon newWeapon)
        {
            if (hero.EquippedWeapon != null)
            {
                Console.WriteLine($"[{hero.Name}] прибра {hero.EquippedWeapon.GetDescription()} обратно в инвентара.");
                hero.Inventory.Add(hero.EquippedWeapon);
            }

            hero.EquippedWeapon = newWeapon;
            hero.Inventory.Remove(newWeapon);
        }
    }
}
