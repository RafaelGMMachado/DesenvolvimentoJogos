using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Golpes : MonoBehaviour
{
    [SerializeField] private int danoDoGolpe;

    private void OnTriggerEnter2D(Collider2D other){
        if(other.gameObject.GetComponent<VidaDoJogador>() != null) // Se o objeto que recebeu uma colisão tiver o componente de vida do jogador
            other.gameObject.GetComponent<VidaDoJogador>().LevarDano(danoDoGolpe);

        else if(other.gameObject.GetComponent<VidaDoInimigo>() != null){ // Se o objeto que recebeu uma colisão tiver o componente de vida do inimigo
            other.gameObject.GetComponent<VidaDoInimigo>().LevarDano(danoDoGolpe);
        }

        else if(other.gameObject.GetComponent<BossVida>() != null){ // Se o objeto que recebeu uma colisão tiver o componente de vida do boss
            other.gameObject.GetComponent<BossVida>().LevarDano(danoDoGolpe);
        }

        else if(other.gameObject.GetComponent<ControleDoInimigoTutorial>() != null){ // Se o objeto que recebeu uma colisão tiver o componente do inimigo do tutorial
            other.gameObject.GetComponent<ControleDoInimigoTutorial>().LevarDano(danoDoGolpe);
        }
    }
}
