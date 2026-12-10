using Unity.AppUI.UI;
using UnityEngine;



public class Efectos : MonoBehaviour
{
    public UnityEngine.UI.Text Puntos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter(Collider other)
    {
        other.gameObject.SetActive(false);
        GetComponent<AudioSource>().Play();
        int puntos = int.Parse(this.Puntos.text);
        puntos++;
        this.Puntos.text = puntos.ToString();
        if (puntos >= 1)
        {
            GetComponentInChildren<ParticleSystem>().Play();
        }
    }

}
