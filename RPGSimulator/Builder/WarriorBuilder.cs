using System;

namespace RPGSimulator.Builder
{
    public class WarriorBuilder : HeroBuilder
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
            hero.ClassName = "Warrior";
            hero.Health = 150;
            hero.Strength = 20;
            hero.Intelligence = 5;
            hero.Dexterity = 10;
        }
    }
}