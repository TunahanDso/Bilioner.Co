using BilionerCo.Core;
using UnityEngine;

namespace BilionerCo.UI
{
    public class MainMenuController : MonoBehaviour
    {
        public void OnPlayPressed()
        {
            Debug.Log("[Bilioner.Co] Play butonuna basýldý.");
        }

        public void OnQuitPressed()
        {
            Debug.Log("[Bilioner.Co] Quit butonuna basýldý.");
            Application.Quit();
        }
    }
}