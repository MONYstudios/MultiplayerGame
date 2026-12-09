using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class Health : NetworkBehaviour
{
    [SerializeField] private NetworkVariable<bool> hasPotato = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private NetworkVariable<int> health = new NetworkVariable<int>(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private Canvas deathScreen;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Slider slider;
    public Volume volume;
    private Vignette vignette;
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem[] particleSystems;
    [SerializeField] private Camera animationCamera;
    [SerializeField] private Camera mainCam;
    public override void OnNetworkSpawn()
    {
        health.OnValueChanged += updateHealth;

        volume.profile.TryGet(out vignette);
        animationCamera.enabled = false;

        if (IsServer)
            health.Value = 100;

        reloadUI();
        disableUI();
    }

    public override void OnNetworkDespawn()
    {
        health.OnValueChanged -= updateHealth;
        deathScreen.gameObject.SetActive(false);
    }
    

    public void takeDamage(int damage)
    {
        if (!IsServer) return;
        if (health.Value <= 0) return;

        health.Value -= damage;
        updateHealth(health.Value, health.Value);

        if (health.Value <= 0)
        {
            showDeathScreenClientRpc();
            mainCam.enabled = false;
            animationCamera.enabled = true;
            animationCamera.gameObject.SetActive(true);
            return;
        }
        Debug.Log(health.Value);
    }

    public NetworkVariable<bool> getHasPotato()
    {
        return hasPotato;
    }


    public void updateHealth(int old, int newInt)
    {
        healthText.text = newInt.ToString();
        if (newInt == 0)
            healthText.text = "Dead";
        updateUI();
        Debug.Log("Updated!");
    }

    private void disableUI()
    {
        // Currently pretty empty but it will make sense for scaleability!
        if (!deathScreen.gameObject.activeInHierarchy) return;
        deathScreen.gameObject.SetActive(false);
        Debug.LogError("Hey please make sure to disable the DeathScreen in the Player-Prefab!");
    }

    private void reloadUI()
    {
        slider.value = health.Value;
        healthText.text = health.Value.ToString();
    }
    private void updateUI()
    {
        // Slider
        slider.value = health.Value;

        // Vignette
        float vignetteValue = health.Value / 100f;
        vignette.intensity.value = 1f - vignetteValue;
    }


    [ClientRpc]
    private void showDeathScreenClientRpc()
    {
        if (!IsOwner) return;

        GetComponent<Playermovment>().togglePlayerMovement();
        deathScreen.gameObject.SetActive(true);
    }

    public void respawn()
    {
        if (!IsOwner) return;
        
        health.Value = 100;
        vignette.intensity.value = 0f;

        StartCoroutine(particleSystem());
        deathScreen.gameObject.SetActive(false);
        animator.gameObject.SetActive(true);

        animationCamera.enabled = true;
        mainCam.enabled = false;
        
        animator.ResetTrigger("Respawn");
        animator.SetTrigger("Respawn");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private IEnumerator particleSystem()
    {
        // Wartet damit Animation durchläuft und ein flüssiger übergang somit entsteht
        yield return new WaitForSeconds(0.45f);

        // Startet alle Particle-Systems
        foreach (ParticleSystem particleSystem in particleSystems)
            particleSystem.Play();
        
        yield return new WaitForSeconds(2.2f);

        // Stopt alle Particle-Systems
        foreach (ParticleSystem particleSystem in particleSystems)
            particleSystem.Stop();

        yield return new WaitForSeconds(1);
        StopAllCoroutines();
    }
    public void OnRespawnAnimationFinished()
    {
        animator.gameObject.SetActive(false);

        mainCam.enabled = true;
        animationCamera.enabled = false;
        GetComponent<Playermovment>().togglePlayerMovement();
    }
}
