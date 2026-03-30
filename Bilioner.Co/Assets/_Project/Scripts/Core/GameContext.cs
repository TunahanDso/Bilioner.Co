namespace BilionerCo.Core
{
    public sealed class GameContext
    {
        public string GameName => GameConstants.GameName;
        public string GameVersion => GameConstants.GameVersion;
    }
}