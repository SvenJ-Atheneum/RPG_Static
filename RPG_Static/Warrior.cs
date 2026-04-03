using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_Static
{
    internal class Warrior : Character
    {
        public int ArmorRating { get; set; }

        public Warrior(string name, int hp, int attackPower, int armorRating)
            : base(name, hp, attackPower) // Aanroep parent-constructor 
        {
            ArmorRating = armorRating;
        }

        public override string Attack() // Eigen implementatie van Attack
        {
            return $"{Name} zwaait met een zwaard voor {AttackPower + ArmorRating} schade!";
        }
    }
}
