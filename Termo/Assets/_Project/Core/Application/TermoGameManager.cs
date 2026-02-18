using UnityEngine;
using RagazziStudios.Core.Infrastructure;
using RagazziStudios.Core.Infrastructure.Storage;
using RagazziStudios.Core.Application;
using RagazziStudios.Termo.Domain;

namespace RagazziStudios.Termo.Application
{
    /// <summary>
    /// Singleton principal do Termo BR. Inicializa serviços e orquestra o fluxo do jogo.
    /// Persiste entre cenas via DontDestroyOnLoad.
    ///
    /// Responsabilidades:
    ///   - Inicializar IStorageService, IWordBankService, StatsManager, StateMachine
    ///   - Criar e gerenciar a partida ativa (TermoGame)
    ///   - Expor API para UI: StartGame, SubmitGuess
    /// </summary>
    public class TermoGameManager : MonoBehaviour
    {
        private static TermoGameManager _instance;
        public static TermoGameManager Instance => _instance;

        // ─── Subsistemas ──────────────────────────────────────────────────
        public TermoGameStateMachine StateMachine { get; private set; }
        public StatsManager StatsManager { get; private set; }
        public IWordBankService WordBank { get; private set; }
        public SceneTransition SceneTransition { get; private set; }

        // ─── Partida ativa ────────────────────────────────────────────────
        public TermoGame CurrentGame { get; private set; }

        // ─── Eventos para a UI ────────────────────────────────────────────
        public event System.Action<TermoGame> OnGameStarted;
        public event System.Action<TermoGame> OnGuessSubmitted;
        public event System.Action<TermoGame> OnGameEnded;

        // ─────────────────────────────────────────────────────────────────

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            Initialize();
        }

        private void Initialize()
        {
            // Storage
            var storage = new PlayerPrefsStorage();
            ServiceLocator.Register<IStorageService>(storage);

            // Stats
            StatsManager = new StatsManager();
            StatsManager.Initialize(storage);

            // Word bank
            var bank = new WordBankService();
            bank.Load();
            WordBank = bank;
            ServiceLocator.Register<IWordBankService>(bank);

            // Scene transition (componente no mesmo GameObject ou filho)
            SceneTransition = GetComponentInChildren<SceneTransition>(true);

            // State machine
            StateMachine = new TermoGameStateMachine();
            StateMachine.TransitionTo(TermoGameStateType.MainMenu);

            Debug.Log("[TermoGameManager] Initialized.");
        }

        // ─── API Pública ───────────────────────────────────────────────────

        /// <summary>Inicia uma nova partida no modo especificado.</summary>
        public void StartGame(GameMode mode)
        {
            var targets = WordBank.GetRandomTargets((int)mode);
            CurrentGame = new TermoGame(mode, targets);

            StateMachine.TransitionTo(TermoGameStateType.Playing);
            OnGameStarted?.Invoke(CurrentGame);

            Debug.Log($"[TermoGameManager] Partida iniciada: modo={mode}");
        }

        /// <summary>
        /// Submete uma tentativa à partida ativa.
        /// Retorna false se a palavra não é válida ou o jogo não está em andamento.
        /// </summary>
        public bool SubmitGuess(string word)
        {
            if (CurrentGame == null || CurrentGame.Result != GameResult.Playing)
                return false;

            word = word.ToUpper();

            if (!WordBank.IsValidGuess(word))
            {
                Debug.Log($"[TermoGameManager] Palavra inválida: {word}");
                return false;
            }

            CurrentGame.SubmitGuess(word);
            OnGuessSubmitted?.Invoke(CurrentGame);

            if (CurrentGame.Result == GameResult.Won)
            {
                StatsManager.RecordWin(CurrentGame.AttemptCount);
                StateMachine.TransitionTo(TermoGameStateType.Win);
                OnGameEnded?.Invoke(CurrentGame);
            }
            else if (CurrentGame.Result == GameResult.Lost)
            {
                StatsManager.RecordLoss();
                StateMachine.TransitionTo(TermoGameStateType.Lose);
                OnGameEnded?.Invoke(CurrentGame);
            }

            return true;
        }
    }
}
