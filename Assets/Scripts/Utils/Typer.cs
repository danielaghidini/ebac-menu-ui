using System.Collections;
using TMPro;
using UnityEngine;

// Escreve a frase letra por letra, como se alguem estivesse digitando
public class Typer : MonoBehaviour
{
    public TextMeshProUGUI textMesh;
    public float timeBetweenLetters = .05f;
    public string phrase;

    // Comeca vazio toda vez que o texto aparece
    private void OnEnable()
    {
        textMesh.text = "";
    }

    public void StartType()
    {
        StopAllCoroutines();
        StartCoroutine(Type(phrase));
    }

    IEnumerator Type(string s)
    {
        textMesh.text = "";

        foreach (char letter in s.ToCharArray())
        {
            textMesh.text += letter;
            yield return new WaitForSeconds(timeBetweenLetters);
        }
    }
}
