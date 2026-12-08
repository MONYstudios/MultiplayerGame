using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class Health : NetworkBehaviour
{
    [SerializeField] private NetworkVariable<int> health = new NetworkVariable<int>(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private Canvas deathScreen;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Slider slider;
    public Volume volume;
    private Vignette vignette;
    public override void OnNetworkSpawn()
    {
        
        health.OnValueChanged += updateHealth;

        healthText.text = health.Value.ToString();
        volume.profile.TryGet(out vignette);

        if (IsServer)
            health.Value = 100;
        
    }

    private void updateSlider()
    {
        slider.value = health.Value;
        float vignetteValue = health.Value / 100f;
        vignette.intensity.value = 1f - vignetteValue;
        
    }

    public override void OnNetworkDespawn()
    {
        health.OnValueChanged -= updateHealth;
    }

    public void takeDamage(int damage)
    {
        if (!IsServer) return;
        if (health.Value <= 0) return;

        int oldHealth = health.Value;
        health.Value -= damage;
        updateHealth(health.Value, health.Value);

        if (health.Value <= 0)
        {
            Debug.Log("Du bist gestorben!");
            showDeathScreenClientRpc();
            return;
        }
        Debug.Log(health.Value);
    }

    public void updateHealth(int old, int newInt)
    {
        healthText.text = newInt.ToString();
        if (newInt == 0)
            healthText.text = "☠️";
        updateSlider();
            
        Debug.Log("Updated!");
    }

    
    [ClientRpc]
    private void showDeathScreenClientRpc()
    {
        if (!IsOwner) return;

        GetComponent<Playermovment>().canWalk = false;
        deathScreen.gameObject.SetActive(true);
    }
}
