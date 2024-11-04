using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FimDaFase : MonoBehaviour
{
    [SerializeField] protected float tempoParaEscurecer;
    [SerializeField] protected float tempoParaCarregarNovaFase;
    
    [SerializeField] protected string nomeProxFase;

    public IEnumerator EscurecerTela(){
        yield return new WaitForSeconds(tempoParaEscurecer);
        UIManager.instance.EscurecerImagemDeTransicao();

        yield return new WaitForSeconds(tempoParaCarregarNovaFase);
        SceneManager.LoadScene(nomeProxFase);
    }

    protected virtual void OnTriggerEnter2D(Collider2D other){
        if (other.gameObject.GetComponent<ControleDoJogador>() != null){
            ControleDoInimigo[] inimigosNaFase = FindObjectsOfType<ControleDoInimigo>();
            if (inimigosNaFase.Length == 0)
                StartCoroutine(EscurecerTela());
        }
    }
}
