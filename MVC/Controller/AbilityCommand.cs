using AbilitySystem.Model;

namespace AbilitySystem.Controller
{
    public interface ICommand
    {
        void Execute();
    }

    public class AbilityCommand : ICommand
    {
        private readonly AbilityData _data;
        public float duration => _data.duration;

        public AbilityCommand(AbilityData data)
        {
            _data = data;
        }

        public void Execute()
        {
            EventBus<PlayerAnimationEvent>.Raise(new PlayerAnimationEvent
            {
                animationHash = _data.animationClipHash
            });
        }
    }

    public struct PlayerAnimationEvent : IEvent
    {
        public int animationHash;
    }
}