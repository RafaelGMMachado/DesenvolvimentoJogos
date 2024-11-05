using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PainelGameOver : MonoBehaviour
{
    [SerializeField] private string nomeDoMenu;
    [SerializeField] private string nomeDaPrimeiraFase;
    
    private void Start(){
        SoundManager.instance.TocarMusicaDeGameOver();
    }

    public void Continuar(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        SoundManager.instance.TocarMusicaDeFundo();
    }
    
    public void Reiniciar(){
        SceneManager.LoadScene(nomeDaPrimeiraFase);
        SoundManager.instance.TocarMusicaDeFundo();
    }

    public void VoltarAoMenu(){
        SceneManager.LoadScene(nomeDoMenu);
    }
}
