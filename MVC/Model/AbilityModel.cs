using AbilitySystem.Controller;

namespace AbilitySystem.Model
{
    public class AbilityModel
    {
        public readonly ObservableList<Ability> abilities = new();

        public void Add(Ability ability)
        {
            abilities.Add(ability);
        }
    }

    public class Ability
    {
        public readonly AbilityData data;

        public Ability(AbilityData data)
        {
            this.data = data;
        }
        
        public AbilityCommand CreateCommand()
        {
            return new AbilityCommand(data);
        }
    }
}