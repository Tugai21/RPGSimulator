using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGSimulator.Decorator
{
    public class BaseSword : Weapon
    {
        public override string GetDescription() => "Базов Меч";
        public override int GetDamage() => 15;
        public override int GetRequiredStrength() => 10;
        public override int GetRequiredIntelligence() => 0;
        public override int GetRequiredDexterity() => 5;
    }
}
