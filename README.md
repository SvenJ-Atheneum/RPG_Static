# Oefening: Static in C# (RPG Characters)

In deze oefening gaan we de `static` modifier gebruiken om gegevens bij te houden die over de hele klasse gedeeld worden, in plaats van per individueel object.

## 1. De Basiscode
Kopieer de onderstaande klassen naar je project. Deze vormen de basis van onze RPG.

```csharp
// Character.cs
using System;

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

// Warrior.cs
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

// Mage.cs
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

// Program.cs
using System;

internal class Program
{
    static void Main()
    {
        Character c1 = new Warrior("Aragorn", 100, 20, 5);
        Character c2 = new Mage("Gandalf", 80, 25, 50);
        Character c3 = new Warrior("Boromir", 90, 18, 4);

        Console.WriteLine("Totaal aantal characters:");
        Console.WriteLine(Character.GetTotalCharacters());
    }
}
```

**Opdrachten (stap voor stap):**

**Stap 1** - Voeg een `static` field `TotalCharacters` toe aan de `Character`-klasse. Zorg dat elke keer dat er een nieuw character wordt aangemaakt (ongeacht welk type), dit getal met 1 stijgt. Maak ook een static method `GetTotalCharacters()` die dit getal teruggeeft. We testen dit in `Main()` door een paar characters aan te maken en het totaal te printen.

**Stap 2** - Voeg een `static` field `HighestHP` en een `static` field `StrongestCharacterName` toe. Pas de constructor (van Character!) aan zodat bij elk nieuw object gecheckt wordt: is de HP van dit character hoger dan de huidige `HighestHP`? Zo ja, update beide static fields. Maak een static method `GetStrongest()` die een string teruggeeft in de stijl van: `"Strongest character: Sauron with 150 HP"`. Test in `Main()`.

**Stap 3 (bonus, voor wie snel klaar is)** - Maak een *nieuwe* static klasse `BattleSimulator` met een static method `SimulateFight(Character a, Character b)`. Deze method print de Attack() van beide characters en bepaalt op basis van hun AttackPower wie wint. Iets als:
```
Gandalf casts a fireball for 40 damage!
Aragorn swings a sword for 35 damage!
Gandalf wins the battle!
static_oefening.md
Pagina 5 van 5
