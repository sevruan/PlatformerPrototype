using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Slider hpBar;
    public TMP_Text hpText;
    public PlayerController player;

    void Update()
    {
        if (player == null) return;

        float fraction = player.maxHP > 0 ? (float)player.currentHP / player.maxHP : 0f;

        if (hpBar != null)
        {
            hpBar.value = fraction;

            if (hpBar.fillRect != null)
            {
                Image fill = hpBar.fillRect.GetComponent<Image>();

                if (fill != null)
                {
                    if (fraction > 0.6f)
                        fill.color = Color.green;
                    else if (fraction > 0.3f)
                        fill.color = Color.yellow;
                    else
                        fill.color = Color.red;
                }
            }
        }

        if (hpText != null)
            hpText.text = "HP: " + player.currentHP + " / " + player.maxHP;
    }
}
