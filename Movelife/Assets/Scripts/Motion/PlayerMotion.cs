namespace Movelife.Motion
{
    public enum PlayerGesture
    {
        None,
        Still,
        LeftArmRaised,
        RightArmRaised,
        ArmsRaised,
        Jump,
        RunInPlace
    }

    public readonly struct PlayerMotion
    {
        public PlayerMotion(PlayerGesture gesture, float intensity)
        {
            Gesture = gesture;
            Intensity = intensity;
        }

        public PlayerGesture Gesture { get; }
        public float Intensity { get; }
    }
}
