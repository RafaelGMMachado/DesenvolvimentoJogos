using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FimDaFase : MonoBehaviour
{
    [SerializeField] private float tempoParaEscurecer;
    [SerializeField] private float tempoParaCarregarNovaFase;
    
    [SerializeField] private string nomeProxFase;

    private IEnumerator EscurecerTela(){
        yield return new WaitForSeconds(tempoParaEscurecer);
        UIManager.instance.EscurecerImagemDeTransicao();

        yield return new WaitForSeconds(tempoParaCarregarNovaFase);
        SceneManager.LoadScene(nomeProxFase);
    }

    private void OnTriggerEnter2D(Collider2D other){
        if (other.gameObject.GetComponent<ControleDoJogador>() != null){
            ControleDoInimigo[] inimigosNaFase = FindObjectsOfType<ControleDoInimigo>();
            if (inimigosNaFase.Length == 0){}
                StartCoroutine(EscurecerTela());
        }
    }
}
