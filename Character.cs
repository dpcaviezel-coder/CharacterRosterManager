namespace CharacterRosterManager
{
    public class Character
    {
        public string Name { get; set; }
        public CharClass CharacterClass { get; set; }
        public int Level { get; set; }
        public Health Health { get; set; }

        public Character(string name, CharClass charClass, int level, Health health)
        {
            Name = name;
            CharacterClass = charClass;
            Level = level;
            Health = health;
        }
    }
}
