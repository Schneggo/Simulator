using Assets.Scripts.Infrastructure.StateMachine;

namespace Assets.Scripts.Infrastructure.StateMachine
{
    public interface IStateMachine
    {
        public IState GetCurrentState { get; }

        public abstract void ChangeState(IState state);

        public abstract void Update();

        public abstract void FixedUpdate();
    }
}