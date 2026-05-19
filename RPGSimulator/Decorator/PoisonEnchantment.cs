using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGSimulator.Decorator
{
    namespace RpgSimulator.Decorator
    {
        public class PoisonEnchantment : WeaponDecorator
        {
            public PoisonEnchantment(Weapon weapon) : base(weapon) { }

            public override string GetDescription() => _weapon.GetDescription() + " (Намазан с Отрова)";
            public override int GetDamage() => _weapon.GetDamage() + 8;
            public override int GetRequiredStrength() => _weapon.GetRequiredStrength();
            public override int GetRequiredIntelligence() => _weapon.GetRequiredIntelligence();
            public override int GetRequiredDexterity() => _weapon.GetRequiredDexterity() + 10;
        }
    }
}
