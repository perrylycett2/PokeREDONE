using System.Threading.Tasks;
using UnityEngine;
using PokeREDONE.Core;
using PokeREDONE.Data;

namespace PokeREDONE.Overworld
{
    [RequireComponent(typeof(Collider))]
    public sealed class EncounterZone : MonoBehaviour
    {
        [SerializeField] private string zoneId = "TallGrass_01";
        [SerializeField, Range(0f, 1f)] private float encounterChancePerCheck = 0.12f;
        [SerializeField, Min(0.1f)] private float checkInterval = 0.75f;
        [SerializeField] private PokemonData[] possibleWildPokemon;
        [SerializeField] private int minWildLevel = 2;
        [SerializeField] private int maxWildLevel = 5;

        private float nextCheckTime;
        private bool encounterRequestInFlight;

        private void Reset()
        {
            Collider triggerCollider = GetComponent<Collider>();
            triggerCollider.isTrigger = true;
        }

        private void OnTriggerStay(Collider other)
        {
            if (!other.GetComponent<OverworldPlayerController>())
            {
                return;
            }

            if (Time.time < nextCheckTime || encounterRequestInFlight)
            {
                return;
            }

            nextCheckTime = Time.time + checkInterval;

            if (GameManager.Instance != null && GameManager.Instance.IsInEncounter)
            {
                return;
            }

            if (Random.value > encounterChancePerCheck)
            {
                return;
            }

            _ = RequestEncounterAsync();
        }

        private async Task RequestEncounterAsync()
        {
            if (SceneTransitionManager.Instance == null)
            {
                Debug.LogWarning($"EncounterZone '{zoneId}' could not start a battle because no SceneTransitionManager exists.", this);
                return;
            }

            encounterRequestInFlight = true;
            EncounterData encounterData = BuildEncounterData();
            await SceneTransitionManager.Instance.EnterBattleAsync(encounterData);
            encounterRequestInFlight = false;
        }

        private EncounterData BuildEncounterData()
        {
            PokemonData selectedPokemon = null;
            if (possibleWildPokemon != null && possibleWildPokemon.Length > 0)
            {
                selectedPokemon = possibleWildPokemon[Random.Range(0, possibleWildPokemon.Length)];
            }

            return new EncounterData
            {
                WildPokemon = selectedPokemon,
                WildPokemonLevel = Random.Range(minWildLevel, maxWildLevel + 1),
                EncounterZoneId = zoneId,
                IsTestEncounter = selectedPokemon == null
            };
        }
    }
}
