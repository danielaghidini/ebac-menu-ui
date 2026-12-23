using System.Collections.Generic;
using UnityEngine;

namespace Screens
{
    // Controla qual tela esta aparecendo
    public class ScreenManager : MonoBehaviour
    {
        public static ScreenManager Instance;

        public List<ScreenBase> screenBases;
        public ScreenType startScreen = ScreenType.Panel;

        private ScreenBase _currentScreen;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            HideAll();
            ShowByType(startScreen);
        }

        public void ShowByType(ScreenType type)
        {
            // Esconde a tela atual
            if (_currentScreen != null) _currentScreen.Hide();

            // Procura na lista a tela do tipo pedido e mostra
            var nextScreen = screenBases.Find(i => i.screenType == type);
            nextScreen.Show();
            _currentScreen = nextScreen;
        }

        private void HideAll()
        {
            foreach (var screen in screenBases)
            {
                screen.Hide();
            }
        }
    }
}
