using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGSimulator.Decorator
{
    public class FireEnchantment : WeaponDecorator
    {
        public FireEnchantment(Weapon weapon) : base(weapon) { }

        public override string GetDescription() => $"{_weapon.GetDescription()} + Огнена аура";
        public override int GetDamage() => _weapon.GetDamage() + 10;
        public override int GetRequiredStrength() => _weapon.GetRequiredStrength() + 5;
        public override int GetRequiredIntelligence() => _weapon.GetRequiredIntelligence() + 5;
        public override int GetRequiredDexterity() => _weapon.GetRequiredDexterity();
    }
}
