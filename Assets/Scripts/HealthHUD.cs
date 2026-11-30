using UnityEngine;
using UnityEngine.UI;

public class HealthHUD : MonoBehaviour
{
    public PlayerHealth playerHealth;

    public Image[] heartImages;

    public Sprite fullHeart;
    public Sprite emptyHeart;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateHearts();
    }

    void Update()
    {
        UpdateHearts();
    }

    // Update is called once per frame
    void UpdateHearts()
    {
        if (playerHealth == null)
        {
            
            return;
        }

        

        for (int i = 0; i < heartImages.Length; i++)
        {
            if(heartImages[i] == null)
            {
                continue;
            }

            if (i < playerHealth.CurrentHealth)
            {
                heartImages[i].sprite = fullHeart;
            }
            else
            {
                heartImages[i].sprite = emptyHeart;
            }
        }
    }
}
