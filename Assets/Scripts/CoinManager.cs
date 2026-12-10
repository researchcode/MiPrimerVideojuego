
using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    public int monedasNecesarias = 1;
    private int monedasRecolectadas = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            monedasRecolectadas++;

            Debug.Log("Monedas recolectadas: " + monedasRecolectadas);
            Debug.Log("Monedas necesarias: " + monedasNecesarias);

            Destroy(other.gameObject);

            if (monedasRecolectadas >= monedasNecesarias)
            {
                Debug.Log("¡FELICITACIONES! ¡HAS GANADO!");
            }
            else
            {
                Debug.Log("Todavía necesitas más monedas.");
            }
        }
    }
}
