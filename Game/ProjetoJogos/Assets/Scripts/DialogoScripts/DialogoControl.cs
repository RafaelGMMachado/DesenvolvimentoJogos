using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogoControl : MonoBehaviour
{
    [SerializeField] protected GameObject[] dialogos;
    protected int dialogoAtual;
    protected int dialogoMax;

    protected void Iniciar()
    {
        dialogoAtual = 0;
        dialogoMax = dialogos.Length;
        StartCoroutine(MostrarDialogoComEspera(3));
    }

    protected void PassarDialogoAoClicarE()
    {
        if (dialogoAtual <= dialogoMax && Input.GetKeyUp(KeyCode.E)){
            dialogos[dialogoAtual].SetActive(false);
            dialogoAtual += 1;
            dialogos[dialogoAtual].SetActive(true);
        }
    }

    protected IEnumerator MostrarDialogoComEspera(int espera){
        yield return new WaitForSeconds(espera);
        dialogos[dialogoAtual].SetActive(true);
    }
}
