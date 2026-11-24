using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable))]
public class VRGun : MonoBehaviour
{
    [Header("Gun Setup")]
    public Transform muzzle;
    public GameObject bulletPrefab;
    public float bulletSpeed = 35f;
    public float fireRate = 0.25f;

    [Header("Ammunition")]
    public int magazineSize = 12;
    public float reloadTime = 1.2f;

    [Header("Input Actions")]
    [Tooltip("Bind this to the right controller trigger, for example.")]
    public InputActionReference fireAction;
    [Tooltip("Bind this to a controller button used for reloading.")]
    public InputActionReference reloadAction;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    private int currentAmmo;
    private float nextFireTime;
    private bool isReloading;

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
        if (isReloading || currentAmmo <= 0)
            return;

        if (RangeGameManager.Instance == null ||
            !RangeGameManager.Instance.IsRoundActive)
            return;

        if (Time.time < nextFireTime)
            return;

        if (muzzle == null || bulletPrefab == null)
        {
            Debug.LogWarning("Assign the Muzzle and Bullet Prefab on the VR Gun.");
            return;
        }

        nextFireTime = Time.time + fireRate;
        currentAmmo--;

        GameObject bulletObject = Instantiate(
            bulletPrefab, muzzle.position, muzzle.rotation);

        ProjectileBullet bullet = bulletObject.GetComponent<ProjectileBullet>();

        if (bullet != null)
            bullet.Launch(muzzle.forward, bulletSpeed);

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
}
