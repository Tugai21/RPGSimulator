using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGSimulator.Decorator
{
    public class BaseStaff : Weapon
    {
        public override string GetDescription() => "Прост жезъл";
        public override int GetDamage() => 12;
        public override int GetRequiredStrength() => 5;
        public override int GetRequiredIntelligence() => 15;
        public override int GetRequiredDexterity() => 5;
    }
}
