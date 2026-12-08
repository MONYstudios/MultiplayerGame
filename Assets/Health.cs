using TMPro;
using Unity.Netcode;
using UnityEngine;

public class Health : NetworkBehaviour
{
    [SerializeField] private NetworkVariable<int> health = new NetworkVariable<int>(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private Canvas deathScreen;
    [SerializeField] private TextMeshProUGUI healthText;
    public override void OnNetworkSpawn()
    {
        health.OnValueChanged += updateHealthText;

        healthText.text = health.Value.ToString();

        if (IsServer)
            health.Value = 100;
    }

    public override void OnNetworkDespawn()
    {
        health.OnValueChanged -= updateHealthText;
    }

    public void takeDamage(int damage)
    {
        if (!IsServer) return;
        if (health.Value <= 0) return;

        int oldHealth = health.Value;
        health.Value -= damage;
        updateHealthText(health.Value, health.Value);

        if (health.Value <= 0)
        {
            Debug.Log("Du bist gestorben!");
            showDeathScreenClientRpc();
            return;
        }
        Debug.Log(health.Value);
    }

    public void updateHealthText(int old, int newInt)
    {
        healthText.text = newInt.ToString();
        if (newInt == 0)
            healthText.text = "☠️";
            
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
