using UnityEngine;
using PokeREDONE.Data;

namespace PokeREDONE.Battle
{
    public sealed class BattleUnit : MonoBehaviour
    {
        [SerializeField] private PokemonData pokemonData;
        [SerializeField] private int level = 5;
        [SerializeField] private SpriteRenderer spriteRenderer;

        public PokemonData PokemonData => pokemonData;
        public int Level => level;
        public int CurrentHP { get; private set; }
        public int MaxHP { get; private set; }
        public bool IsFainted => CurrentHP <= 0;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }
        }

        public void Initialize(PokemonData data, int pokemonLevel)
        {
            pokemonData = data;
            level = Mathf.Max(1, pokemonLevel);
            MaxHP = CalculateMaxHP(data, level);
            CurrentHP = MaxHP;
            ApplyIdleSprite();
        }

        public void TakeDamage(int amount)
        {
            CurrentHP = Mathf.Max(0, CurrentHP - Mathf.Max(0, amount));
        }

        private void ApplyIdleSprite()
        {
            if (spriteRenderer == null || pokemonData == null || pokemonData.IdleSprites == null || pokemonData.IdleSprites.Length == 0)
            {
                return;
            }

            spriteRenderer.sprite = pokemonData.IdleSprites[0];
        }

        private static int CalculateMaxHP(PokemonData data, int pokemonLevel)
        {
            int baseHp = data != null ? data.BaseStats.HP : 45;
            return Mathf.Max(1, baseHp + pokemonLevel * 2);
        }
    }
}
