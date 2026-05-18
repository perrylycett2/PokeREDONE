using UnityEngine;

namespace PokeREDONE.Data
{
    public enum PokemonType
    {
        Normal,
        Fire,
        Water,
        Grass,
        Electric,
        Ice,
        Fighting,
        Poison,
        Ground,
        Flying,
        Psychic,
        Bug,
        Rock,
        Ghost,
        Dragon,
        Dark,
        Steel,
        Fairy
    }

    public enum DamageCategory
    {
        Physical,
        Special,
        Status
    }

    [CreateAssetMenu(fileName = "MoveData", menuName = "PokeREDONE/Data/Move")]
    public sealed class MoveData : ScriptableObject
    {
        [SerializeField] private string moveName = "Tackle";
        [SerializeField] private PokemonType type = PokemonType.Normal;
        [SerializeField, Min(0)] private int power = 40;
        [SerializeField, Range(1, 100)] private int accuracy = 100;
        [SerializeField] private DamageCategory damageCategory = DamageCategory.Physical;

        public string MoveName => moveName;
        public PokemonType Type => type;
        public int Power => power;
        public int Accuracy => accuracy;
        public DamageCategory DamageCategory => damageCategory;
    }
}
