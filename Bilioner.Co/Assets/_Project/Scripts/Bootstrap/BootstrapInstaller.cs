using BilionerCo.Core;
using UnityEngine;

namespace BilionerCo.Bootstrap
{
    public class BootstrapInstaller : MonoBehaviour
    {
        private GameContext _gameContext;
        private GameLifetime _gameLifetime;

        public GameContext GameContext => _gameContext;
        public GameLifetime GameLifetime => _gameLifetime;

        public void Install()
        {
            _gameContext = new GameContext();
            _gameLifetime = new GameLifetime();

            Debug.Log($"[{_gameContext.GameName}] BootstrapInstaller kurulum tamamlandý.");
        }
    }
}