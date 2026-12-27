using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ArenaManager : MonoBehaviour
{
    [SerializeField] EnemyCombat sentinel;
    [SerializeField] PlayerInput player;

    [Header("UI")]
    [SerializeField] GameObject healthBarHUD;
    [SerializeField] Image healthFill;
    [SerializeField] Text healthText;
    [SerializeField] Text clearText;

    float previousHealth = -1f;
    EnemyCombat.Zone? previousHit;

    void Update()
    {
        if (sentinel == null)
        {
            healthBarHUD.SetActive(false);
            clearText.gameObject.SetActive(true);
            player.DeactivateInput();
            player.GetComponent<PlayerMovement>().enabled = false;
            player.GetComponent<PlayerRotation>().enabled = false;
            player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            enabled = false;
            return;
        }

        if (previousHealth == sentinel.Health && previousHit == sentinel.LastHit)
            return;

        previousHealth = sentinel.Health;
        previousHit = sentinel.LastHit;
        healthFill.fillAmount = sentinel.Health / sentinel.MaxHealth;
        string hit = previousHit.HasValue ? $"    /    {previousHit}" : "";
        healthText.text = $"SENTINEL    {Mathf.CeilToInt(sentinel.Health)} / {sentinel.MaxHealth}{hit}";
    }
}
