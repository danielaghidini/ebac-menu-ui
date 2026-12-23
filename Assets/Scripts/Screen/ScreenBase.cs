using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Screens
{
    // Base das telas: mostra e esconde os objetos com animacao
    public class ScreenBase : MonoBehaviour
    {
        public ScreenType screenType;
        public List<Transform> listOfObjects;
        public List<Typer> listOfPhrases;

        [Header("Animation")]
        public float delayBetweenObjects = .1f;
        public float animationDuration = .3f;

        public virtual void Show()
        {
            ShowObjects();
        }

        public virtual void Hide()
        {
            HideObjects();
        }

        private void HideObjects()
        {
            // Cancela o texto que ainda ia comecar
            CancelInvoke();

            foreach (var obj in listOfObjects)
            {
                // Termina a animacao, para o objeto nao ficar com a escala pela metade
                obj.DOComplete();
                obj.gameObject.SetActive(false);
            }
        }

        private void ShowObjects()
        {
            for (int i = 0; i < listOfObjects.Count; i++)
            {
                var obj = listOfObjects[i];

                // Liga o objeto e anima da escala 0 ate a escala dele, um depois do outro
                obj.gameObject.SetActive(true);
                obj.DOScale(0, animationDuration).From().SetDelay(i * delayBetweenObjects);
            }

            // Comeca a digitar os textos depois que os objetos aparecem
            Invoke(nameof(StartType), listOfObjects.Count * delayBetweenObjects + animationDuration);
        }

        private void StartType()
        {
            foreach (var phrase in listOfPhrases)
            {
                phrase.StartType();
            }
        }
    }
}
