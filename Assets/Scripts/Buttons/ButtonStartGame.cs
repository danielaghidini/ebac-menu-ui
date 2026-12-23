using DG.Tweening;
using UnityEngine;

// Botao Jogar: solta particulas, gira a imagem e digita uma frase
public class ButtonStartGame : MonoBehaviour
{
    public ParticleSystem particles;
    public Transform image;
    public Typer typer;
    public float rotateDuration = .5f;

    public void OnClick()
    {
        particles.Play();

        // Termina o giro anterior e da uma volta completa
        image.DOComplete();
        image.DORotate(new Vector3(0, 0, 360), rotateDuration, RotateMode.FastBeyond360);

        typer.StartType();
    }
}
