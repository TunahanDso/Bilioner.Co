using BilionerCo.Core;
using UnityEngine;

namespace BilionerCo.Bootstrap
{
    public class GameBootstrap : MonoBehaviour
    {
        private BootstrapInstaller _installer;

        private void Awake()
        {
            _installer = GetComponent<BootstrapInstaller>();

            if (_installer == null)
            {
                Debug.LogError("[Bilioner.Co] BootstrapInstaller bulunamadý.");
                return;
            }

            _installer.Install();

            Debug.Log($"[{_installer.GameContext.GameName}] Bootstrap baþladý. Versiyon: {_installer.GameContext.GameVersion}");
        }

        private void Start()
        {
            if (_installer == null)
            {
                return;
            }

            _installer.GameLifetime.MarkBootstrapped();
            Debug.Log($"[{_installer.GameContext.GameName}] Ana menüye geçiliyor...");
            SceneLoader.LoadMainMenu();
        }
    }
}