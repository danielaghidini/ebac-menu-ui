using UnityEngine;

namespace Screens
{
    // Fica no botao: ao clicar, abre a tela escolhida
    public class ScreenHelper : MonoBehaviour
    {
        public ScreenType screenType;

        public void OnClick()
        {
            ScreenManager.Instance.ShowByType(screenType);
        }
    }
}
