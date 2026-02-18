using System;
using UnityEngine;

namespace RagazziStudios.Termo.Application
{
    public enum TermoGameStateType
    {
        Boot,
        MainMenu,
        ModeSelect,
        Playing,
        Win,
        Lose
    }

    /// <summary>
    /// State machine simples para o fluxo de telas do Termo BR.
    /// Dispara evento OnStateChanged a cada transição.
    /// </summary>
    public class TermoGameStateMachine
    {
        public TermoGameStateType Current { get; private set; } = TermoGameStateType.Boot;

        /// <summary>Invocado com (estadoAnterior, estadoNovo) a cada transição.</summary>
        public event Action<TermoGameStateType, TermoGameStateType> OnStateChanged;

        public void TransitionTo(TermoGameStateType next)
        {
            if (Current == next) return;

            var prev = Current;
            Current = next;

            Debug.Log($"[Termo/State] {prev} → {next}");
            OnStateChanged?.Invoke(prev, next);
        }
    }
}
