using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGSimulator.Builder
{
    public class MageBuilder : HeroBuilder
    {
        public override void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length < 3)
            {
                throw new ArgumentException("Invalid name.");
            }
            hero.Name = name;
        }

        public override void BuildStats()
        {
            hero.ClassName = "Mage";
            hero.Health = 80;
            hero.Strength = 5;
            hero.Intelligence = 50;
            hero.Dexterity = 15;
        }
    }
}
