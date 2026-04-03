using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_Static
{
    internal class Mage : Character
    {
        public int Mana { get; set; }

        public Mage(string name, int hp, int attackPower, int mana)
            : base(name, hp, attackPower)
        {
            Mana = mana;
        }

        public override string Attack()
        {
            if (Mana >= 10)
            {
                Mana -= 10;
                return $"{Name} werpt een vuurbal voor {AttackPower * 2} schade! (Mana over: {Mana})";
            }
            return $"{Name} heeft geen mana en geeft een simpele klap voor {AttackPower / 2} schade!";
        }
    }
}
