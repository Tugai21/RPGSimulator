using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RPGSimulator.Builder;

namespace RPGSimulator.Command
{
    public class AttackCommand : GameCommand
    {
        private Hero _attacker;
        private Hero _target;
        private int _damageDealt;

        public AttackCommand(Hero attacker, Hero target)
        {
            _attacker = attacker;
            _target = target;
        }

        public override void Execute()
        {
            int weaponDamage = _attacker.EquippedWeapon != null ? _attacker.EquippedWeapon.GetDamage() : 0;
            _damageDealt = _attacker.Strength + weaponDamage;

            _target.Health -= _damageDealt;
            Console.WriteLine($"[Битка] {_attacker.Name} атакува {_target.Name} за {_damageDealt} щети! (Оставаща кръв на {_target.Name}: {_target.Health})");
        }

        public override void Undo()
        {
            _target.Health += _damageDealt;
            Console.WriteLine($"[Undo] Върнати са {_damageDealt} кръв на {_target.Name}. (Текуща кръв: {_target.Health})");
        }
    }
}
