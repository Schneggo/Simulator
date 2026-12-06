using Assets.Scripts.Infrastructure.StateMachine;
using UnityEngine;

namespace Assets.Scripts.Infrastructure.StateMachine
{
    public abstract class StateMachine
    {
        protected IState currentState;

        public abstract void ChangeState(IState state);

        public abstract void Update();

        public abstract void FixedUpdate();

        public IState GetCurrentState => currentState;
    }
}


