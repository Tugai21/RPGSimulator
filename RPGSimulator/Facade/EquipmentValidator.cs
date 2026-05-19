using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RPGSimulator.Builder;
using RPGSimulator.Decorator;

namespace RPGSimulator.Facade
{
    public class EquipmentValidator
    {
        public bool CanEquip(Hero hero, Weapon weapon)
        {
            if (hero.Strength < weapon.GetRequiredStrength())
            {
                Console.WriteLine($"[Грешка] {hero.Name} няма достатъчно Сила! Изисква: {weapon.GetRequiredStrength()}, Има: {hero.Strength}");
                return false;
            }

            if (hero.Intelligence < weapon.GetRequiredIntelligence())
            {
                Console.WriteLine($"[Грешка] {hero.Name} няма достатъчно Интелект! Изисква: {weapon.GetRequiredIntelligence()}, Има: {hero.Intelligence}");
                return false;
            }

            if (hero.Dexterity < weapon.GetRequiredDexterity())
            {
                Console.WriteLine($"[Грешка] {hero.Name} няма достатъчно Ловкост! Изисква: {weapon.GetRequiredDexterity()}, Има: {hero.Dexterity}");
                return false;
            }

            return true;
        }
    }
}   