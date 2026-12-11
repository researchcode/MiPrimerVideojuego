using System;
using System.Collections;
using Unity.AppUI.UI;
using UnityEngine;



public class Efectos : MonoBehaviour
{
    public UnityEngine.UI.Text Puntos;

    public int puntosParaGanar;
    public float duracionParticulas = 3f;

    private bool particulasReproducidas = false;

    void Start()
    {
    }

    void Update()
    {
    }

    void OnTriggerEnter(Collider other)
    {
        other.gameObject.SetActive(false);

        GetComponent<AudioSource>().Play();

        int puntos = int.Parse(this.Puntos.text);
        puntos++;

        Debug.Log(puntos + " tocando moneda");

        this.Puntos.text = puntos.ToString();

        if (puntos >= puntosParaGanar && !particulasReproducidas)
        {
            StartCoroutine(ReproducirParticulas());
        }
    }

    IEnumerator ReproducirParticulas()
    {
        particulasReproducidas = true;

        ParticleSystem particulas =
            GetComponentInChildren<ParticleSystem>();

        particulas.Play();

        yield return new WaitForSeconds(duracionParticulas);

        particulas.Stop();
    }

}
