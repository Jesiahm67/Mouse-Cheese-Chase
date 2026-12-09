using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] hearts;
    [SerializeField] private int maxHearts = 3;

    private int currentHearts;

    void Awake()
    {
        currentHearts = Mathf.Min(maxHearts, hearts.Length);
    }

    void Start()
    {
        currentHearts = maxHearts;
        UpdateHearts();
    }

    public void TakeDamage()
    {
        currentHearts = Mathf.Max(0, currentHearts - 1);
        UpdateHearts();
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].gameObject.SetActive(i < currentHearts);
        }
    }
    public void SetHearts(int amount)
    {
        currentHearts = Mathf.Clamp(amount, 0, hearts.Length);
        UpdateHearts();
    }    
}