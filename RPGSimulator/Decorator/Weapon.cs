using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGSimulator.Decorator
{
    public abstract class Weapon
    {
        public abstract string GetDescription();
        public abstract int GetDamage();
        public abstract int GetRequiredStrength();
        public abstract int GetRequiredIntelligence();
        public abstract int GetRequiredDexterity();
    }
}
