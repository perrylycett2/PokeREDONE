using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using PokeREDONE.Data;
using PokeREDONE.Overworld;

namespace PokeREDONE.Core
{
    /// <summary>
    /// Persistent runtime anchor for player state and the currently active encounter.
    /// Keep this object in the initial overworld scene, or create it through the starter bootstrap tool.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private PlayerState playerState = new PlayerState();
        [SerializeField] private EncounterData currentEncounterData = new EncounterData();

        private OverworldPlayerController overworldPlayer;

        public PlayerState PlayerState => playerState;
        public EncounterData CurrentEncounterData => currentEncounterData;
        public bool IsInEncounter { get; private set; }
        public bool IsOverworldFrozen { get; private set; }

        public event Action<bool> OverworldFreezeChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        public void RegisterPlayer(OverworldPlayerController player)
        {
            overworldPlayer = player;
            overworldPlayer.SetFrozen(IsOverworldFrozen);
        }

        public void SavePlayerTransform(Vector3 position, Quaternion rotation)
        {
            playerState.Position = position;
            playerState.Rotation = rotation;
            playerState.SceneName = SceneManager.GetActiveScene().name;
        }

        public void RestorePlayerTransformIfAvailable(Transform playerTransform)
        {
            if (!playerState.HasSavedPosition || playerTransform == null)
            {
                return;
            }

            playerTransform.SetPositionAndRotation(playerState.Position, playerState.Rotation);
        }

        public void BeginEncounter(EncounterData encounterData)
        {
            currentEncounterData = encounterData ?? new EncounterData();
            IsInEncounter = true;
            SetOverworldFrozen(true);
        }

        public void EndEncounter()
        {
            if (overworldPlayer != null && playerState.HasSavedPosition)
            {
                overworldPlayer.transform.SetPositionAndRotation(playerState.Position, playerState.Rotation);
            }

            IsInEncounter = false;
            currentEncounterData = new EncounterData();
            SetOverworldFrozen(false);
        }

        public void SetOverworldFrozen(bool frozen)
        {
            IsOverworldFrozen = frozen;

            if (overworldPlayer != null)
            {
                overworldPlayer.SetFrozen(frozen);
            }

            OverworldFreezeChanged?.Invoke(frozen);
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            playerState.SceneName = SceneManager.GetActiveScene().name;
        }
    }

    [Serializable]
    public sealed class PlayerState
    {
        public Vector3 Position;
        public Quaternion Rotation = Quaternion.identity;
        public string SceneName;
        public int PartyLeadLevel = 5;
        public bool HasSavedPosition;

        public void MarkPositionSaved()
        {
            HasSavedPosition = true;
        }
    }

    [Serializable]
    public sealed class EncounterData
    {
        public PokemonData WildPokemon;
        public int WildPokemonLevel = 3;
        public string EncounterZoneId;
        public bool IsTestEncounter;
    }
}
