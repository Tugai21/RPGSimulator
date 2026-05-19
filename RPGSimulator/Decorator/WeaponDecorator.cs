using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGSimulator.Decorator
{
        public abstract class WeaponDecorator : Weapon
        {
            protected Weapon _weapon;

            public WeaponDecorator(Weapon weapon)
            {
                _weapon = weapon;
            }

            public override string GetDescription() => _weapon.GetDescription();
            public override int GetDamage() => _weapon.GetDamage();
            public override int GetRequiredStrength() => _weapon.GetRequiredStrength();
            public override int GetRequiredIntelligence() => _weapon.GetRequiredIntelligence();
            public override int GetRequiredDexterity() => _weapon.GetRequiredDexterity();
        }
}
