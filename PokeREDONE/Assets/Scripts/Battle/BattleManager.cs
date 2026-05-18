using UnityEngine;
using PokeREDONE.Core;
using PokeREDONE.Data;

namespace PokeREDONE.Battle
{
    public enum BattleState
    {
        Intro,
        PlayerTurn,
        EnemyTurn,
        Victory,
        Defeat,
        Exit
    }

    public sealed class BattleManager : MonoBehaviour
    {
        [SerializeField] private BattleUnit playerUnit;
        [SerializeField] private BattleUnit enemyUnit;
        [SerializeField] private PokemonData temporaryPlayerPokemon;
        [SerializeField] private PokemonData temporaryEnemyPokemon;
        [SerializeField] private int testPlayerLevel = 5;
        [SerializeField] private int fallbackEnemyLevel = 3;

        public BattleState CurrentState { get; private set; } = BattleState.Intro;

        private void Start()
        {
            StartIntro();
        }

        public void StartIntro()
        {
            CurrentState = BattleState.Intro;

            EncounterData encounterData = GameManager.Instance != null ? GameManager.Instance.CurrentEncounterData : null;
            PokemonData enemyPokemon = encounterData != null && encounterData.WildPokemon != null
                ? encounterData.WildPokemon
                : temporaryEnemyPokemon;
            int enemyLevel = encounterData != null ? encounterData.WildPokemonLevel : fallbackEnemyLevel;

            if (playerUnit != null)
            {
                playerUnit.Initialize(temporaryPlayerPokemon, testPlayerLevel);
            }

            if (enemyUnit != null)
            {
                enemyUnit.Initialize(enemyPokemon, enemyLevel);
            }

            CurrentState = BattleState.PlayerTurn;
        }

        public void PlayerUseTestAttack()
        {
            if (CurrentState != BattleState.PlayerTurn || enemyUnit == null)
            {
                return;
            }

            enemyUnit.TakeDamage(10);
            CurrentState = enemyUnit.IsFainted ? BattleState.Victory : BattleState.EnemyTurn;

            if (CurrentState == BattleState.EnemyTurn)
            {
                RunEnemyTurn();
            }
        }

        public void RunEnemyTurn()
        {
            if (CurrentState != BattleState.EnemyTurn)
            {
                return;
            }

            if (playerUnit != null)
            {
                playerUnit.TakeDamage(6);
                CurrentState = playerUnit.IsFainted ? BattleState.Defeat : BattleState.PlayerTurn;
                return;
            }

            CurrentState = PlayerCanContinue() ? BattleState.PlayerTurn : BattleState.Defeat;
        }

        public void EndBattleFromButton()
        {
            _ = EndBattleAsync();
        }

        public async System.Threading.Tasks.Task EndBattleAsync()
        {
            CurrentState = BattleState.Exit;

            if (SceneTransitionManager.Instance != null)
            {
                await SceneTransitionManager.Instance.ExitBattleAsync();
            }
        }

        private bool PlayerCanContinue()
        {
            return playerUnit == null || !playerUnit.IsFainted;
        }
    }
}
