using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Comida : MonoBehaviour
{
    [SerializeField] private int vidaRecuperada;
    private void OnTriggerEnter2D(Collider2D other){
        if (other.gameObject.GetComponent<VidaDoJogador>() != null){
            other.gameObject.GetComponent<VidaDoJogador>().GanharVida(vidaRecuperada);
            SoundManager.instance.pegarComida.Play();
            Destroy(this.gameObject);
        }
    }
}
