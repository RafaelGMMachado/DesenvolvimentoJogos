using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Efeitos Sonoros")]
    public AudioSource impactoChute;
    public AudioSource impactoSoco;
    public AudioSource pegarComida;
    public AudioSource danoInimigo;
    public AudioSource danoJogador;

    [Header("Efeitos Sonoros")]
    [SerializeField] private AudioSource musicaDeFundo;
    [SerializeField] private AudioSource musicaDeGameOver;

    private void Awake(){
        // DontDestroyOnLoad(this.gameObject); // Evita que o gameobject seja destruido nas trocas de fase. Dessa forma, a trilha sonora não fica resetando 

        if (instance == null)
            instance = this;
        else
            Destroy(this.gameObject); // Um novo soundManager seria destruido
    }

    private void Start()
    {
        TocarMusicaDeFundo();
    }

    public void TocarMusicaDeFundo(){
        musicaDeGameOver.Stop();
        musicaDeFundo.Play();
    }

    public void TocarMusicaDeGameOver(){
        musicaDeFundo.Stop();
        musicaDeGameOver.Play();
    }
}
