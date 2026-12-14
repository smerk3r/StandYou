using UnityEngine;
using System;

namespace StandYou.Game
{
    public enum StandYouRoundState
    {
        Waiting,
        Warmup,
        Live,
        RoundOver
    }

    public sealed class StandYouRoundManager : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float warmupSeconds = 5f;
        [SerializeField, Min(0f)] private float roundSeconds = 100f;

        public StandYouRoundState State { get; private set; } = StandYouRoundState.Waiting;
        public float TimeRemaining { get; private set; }

        public event Action<StandYouRoundState> StateChanged;

        private void Start()
        {
            BeginWarmup();
        }

        private void Update()
        {
            if (State != StandYouRoundState.Warmup && State != StandYouRoundState.Live)
                return;

            TimeRemaining -= Time.deltaTime;
            if (TimeRemaining > 0f) return;

            if (State == StandYouRoundState.Warmup)
                BeginRound();
            else
                FinishRound();
        }

        public void BeginWarmup()
        {
            TimeRemaining = warmupSeconds;
            SetState(StandYouRoundState.Warmup);
        }

        public void BeginRound()
        {
            TimeRemaining = roundSeconds;
            SetState(StandYouRoundState.Live);
        }

        public void FinishRound()
        {
            TimeRemaining = 0f;
            SetState(StandYouRoundState.RoundOver);
        }

        private void SetState(StandYouRoundState next)
        {
            State = next;
            StateChanged?.Invoke(State);
        }
    }
}
