using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable))]
public class VRGun : MonoBehaviour
{
    public Transform muzzle;
    public GameObject bulletPrefab;
    public float bulletSpeed = 35f;
    public float fireRate = 0.25f;

    public int magazineSize = 12;
    public float reloadTime = 1.2f;

    public InputActionReference fireAction;
    public InputActionReference reloadAction;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    private int currentAmmo;
    private float nextFireTime;
    private bool isReloading;

    private AudioSource audioSource;
    
    private void Awake()
    {
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        currentAmmo = magazineSize;
    }

    private void OnEnable()
    {
        if (fireAction != null)
            fireAction.action.performed += OnFire;

        if (reloadAction != null)
            reloadAction.action.performed += OnReload;
    }

    private void OnDisable()
    {
        if (fireAction != null)
            fireAction.action.performed -= OnFire;

        if (reloadAction != null)
            reloadAction.action.performed -= OnReload;
    }

    private void Start()
    {
        UpdateAmmoUI();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            Debug.LogError("No AudioSource found on this gun.");
    }

    private void OnFire(InputAction.CallbackContext context)
    {
        if (!grabInteractable.isSelected)
            return;

        Fire();
    }

    private void OnReload(InputAction.CallbackContext context)
    {
        if (grabInteractable.isSelected)
            Reload();
    }

    private void Fire()
    {
        Debug.Log("Attempting to fire");
        if (isReloading || currentAmmo <= 0)
        {
            Debug.Log("---- ");
            return;
        }

        if (RangeGameManager.Instance == null ||
            !RangeGameManager.Instance.IsRoundActive)
        {
            Debug.Log("xxx");
            return;
        }

        if (Time.time < nextFireTime) {
            Debug.Log("aaa");
            return;
        }


        if (muzzle == null || bulletPrefab == null)
        {
            Debug.Log("Assign the Muzzle and Bullet Prefab on the VR Gun.");
            return;
        }

        nextFireTime = Time.time + fireRate;
        currentAmmo--;

        GameObject bulletObject = Instantiate(
            bulletPrefab, muzzle.position, muzzle.rotation);
        Debug.Log("Spawned!");

        ProjectileBullet bullet = bulletObject.GetComponent<ProjectileBullet>();

        if (bullet != null)
            bullet.Launch(muzzle.forward, bulletSpeed);

        Debug.Log("Launched");

        RangeGameManager.Instance.RegisterShot();
        UpdateAmmoUI();
    }

    private void Reload()
    {
        if (isReloading || currentAmmo == magazineSize)
            return;

        StartCoroutine(ReloadRoutine());
    }

    private System.Collections.IEnumerator ReloadRoutine()
    {
        isReloading = true;
        yield return new WaitForSeconds(reloadTime);

        currentAmmo = magazineSize;
        isReloading = false;
        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        if (RangeGameManager.Instance != null)
            RangeGameManager.Instance.SetAmmo(currentAmmo, magazineSize);
    }

    void Update()
    {

        audioSource.PlayOneShot(audioSource.clip); // Plays once, no loop

    }
}
