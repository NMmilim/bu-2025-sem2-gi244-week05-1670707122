using System.Threading;
using UnityEngine;

public class GameState : MonoBehaviour
{
    public int hitcount = 0;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag ("Enemy"))
        {
            hitcount++;        
        }

        
        if (hitcount >= 500000000)
        {
            Debug.Log("Game Over");
            Time.timeScale = 0f;
        }
    }
}
