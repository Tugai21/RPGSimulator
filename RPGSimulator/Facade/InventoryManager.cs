using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RPGSimulator.Builder;
using RPGSimulator.Decorator;

namespace RPGSimulator.Facade
{
    public class InventoryManager
    {
        private readonly EquipmentValidator _validator = new EquipmentValidator();
        private readonly EquipmentSwapper _swapper = new EquipmentSwapper();

        public void AddToInventory(Hero hero, Weapon weapon)
        {
            hero.Inventory.Add(weapon);
            Console.WriteLine($"[{hero.Name}] добави {weapon.GetDescription()} в инвентара си.");
        }

        public bool TryEquipWeapon(Hero hero, Weapon newWeapon)
        {
            Console.WriteLine($"\n--- Опит за екипиране на: {newWeapon.GetDescription()} ---");

            if (!_validator.CanEquip(hero, newWeapon))
            {
                return false;
            }

            _swapper.Swap(hero, newWeapon);

            Console.WriteLine($"[Успех] {hero.Name} успешно екипира {newWeapon.GetDescription()}!");
            return true;
        }
    }
}
