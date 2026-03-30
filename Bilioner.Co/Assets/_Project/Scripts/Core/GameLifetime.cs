namespace BilionerCo.Core
{
    public sealed class GameLifetime
    {
        public bool IsBootstrapped { get; private set; }

        public void MarkBootstrapped()
        {
            IsBootstrapped = true;
        }
    }
}