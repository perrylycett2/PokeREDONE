using UnityEngine;

namespace PokeREDONE.Data
{
    [CreateAssetMenu(fileName = "PokemonData", menuName = "PokeREDONE/Data/Pokemon")]
    public sealed class PokemonData : ScriptableObject
    {
        [SerializeField] private string pokemonName = "MissingNo";
        [SerializeField, Min(1)] private int dexNumber = 1;
        [SerializeField] private PokemonBaseStats baseStats = new PokemonBaseStats();
        [SerializeField] private Sprite[] idleSprites;
        [SerializeField] private Sprite[] attackSprites;
        [SerializeField] private Sprite[] hurtSprites;
        [SerializeField] private MoveData[] moveList;

        public string PokemonName => pokemonName;
        public int DexNumber => dexNumber;
        public PokemonBaseStats BaseStats => baseStats;
        public Sprite[] IdleSprites => idleSprites;
        public Sprite[] AttackSprites => attackSprites;
        public Sprite[] HurtSprites => hurtSprites;
        public MoveData[] MoveList => moveList;
    }

    [System.Serializable]
    public sealed class PokemonBaseStats
    {
        [Min(1)] public int HP = 45;
        [Min(1)] public int Attack = 49;
        [Min(1)] public int Defense = 49;
        [Min(1)] public int SpecialAttack = 65;
        [Min(1)] public int SpecialDefense = 65;
        [Min(1)] public int Speed = 45;
    }
}
