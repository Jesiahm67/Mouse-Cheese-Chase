using UnityEngine;
public class cheese : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Playerscript player = other.GetComponent<Playerscript>();

        if (player != null)
        {
            player.CollectCheese();
            Destroy(gameObject);
        }
    }
}
