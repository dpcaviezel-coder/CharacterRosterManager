namespace CharacterRosterManager
{
    public class CharacterManager
    {
        private List<Character> characters = new();

        public void AddCharacter(Character character)
        {
            characters.Add(character);
        }

        public void RemoveCharacter(Character character)
        {
            characters.Remove(character);
        }

        public List<Character> SearchCharactersByName(string name)
        {
            return characters.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Character> SearchCharactersByClass(CharacterClass charClass)
        {
            return characters.Where(c => c.CharacterClass == charClass).ToList();
        }

        public void UpdateCharacter(Character character, string newName, CharacterClass newClass, Health newHealth)
        {
            character.Name = newName;
            character.CharacterClass = newClass;
            character.Health = newHealth;
        }

        public void DisplayAllCharacters()
        {
            Console.WriteLine("\nCharacter Roster:");
            foreach (var character in characters)
            {
                Console.WriteLine($"\nName: {character.Name}");
                Console.WriteLine($"Class: {character.CharacterClass}");
                Console.WriteLine($"Health: {character.Health}\n"); 
            }
            Console.WriteLine("================================\n");
        }

        public void ClearAllCharacters()
        {
            characters.Clear();
        }
    }
}
