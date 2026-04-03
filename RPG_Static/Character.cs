using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_Static
{
    internal class Character
    {
        public string Name { get; set; }
        public int HP { get; set; }
        public int AttackPower { get; set; }

        public Character(string name, int hp, int attackPower)
        {
            Name = name;
            HP = hp;
            AttackPower = attackPower;
        }

        public virtual string Attack() // 'virtual' staat overschrijven toe
        {
            return $"{Name} valt aan voor {AttackPower} schade!";
        }
    }
}
