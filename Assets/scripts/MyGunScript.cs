using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.EventSystems; 

public class MyGunScript : MonoBehaviour
{
    // --- SHOOTING SETTINGS ---
    public Transform bulletSpawn;
    public GameObject bulletPrefab;
    public float bulletSpeed = 50f;
    public Transform playerCamera;
    public float timeBetweenShots = 0.1f;

    // --- SOUND SETTINGS ---
    public AudioSource gunAudioSource;
    public AudioClip fireSound;
    public AudioClip reloadSound;

    // --- AMMO SETTINGS ---
    public int maxAmmo = 30;
    private int currentAmmo;
    public float reloadTime = 1.5f;
    private bool isReloading = false;
    private float shotTimer = 0f;

    public TMP_Text ammoText;

    void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoUI();

        if (gunAudioSource == null)
            gunAudioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // --- 2. SAFETY CHECKS (THE FIX) ---
        // If the game is paused (Title Screen), STOP here.
        if (Time.timeScale == 0f) return;

        // If the mouse is hovering over a UI Button, STOP here.
        // (Prevents shooting when clicking "Deploy")
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        // ----------------------------------

        if (isReloading) return;

        // Auto reload if empty
        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        // Manual Reload
        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetButton("Fire1") && Time.time >= shotTimer)
        {
            shotTimer = Time.time + timeBetweenShots;
            Shoot();
        }
    }

    void Shoot()
    {
        currentAmmo--;
        UpdateAmmoUI();

        if (gunAudioSource != null && fireSound != null)
        {
            gunAudioSource.pitch = Random.Range(0.9f, 1.1f); // Random pitch for variety
            gunAudioSource.PlayOneShot(fireSound);
        }

        // Raycast for perfect aim
        Ray ray = playerCamera.GetComponent<Camera>().ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hit))
            targetPoint = hit.point;
        else
            targetPoint = ray.GetPoint(100);

        GameObject bullet = Instantiate(bulletPrefab, bulletSpawn.position, bulletSpawn.rotation);
        Vector3 direction = (targetPoint - bulletSpawn.position).normalized;
        bullet.GetComponent<Rigidbody>().linearVelocity = direction * bulletSpeed;
    }

    IEnumerator Reload()
    {
        isReloading = true;

        // --- PLAY RELOAD SOUND ---
        if (gunAudioSource != null && reloadSound != null)
        {
            gunAudioSource.pitch = 1f; // Reset pitch for reload
            gunAudioSource.PlayOneShot(reloadSound);
        }

        if (ammoText != null) ammoText.text = "Reloading...";

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;
        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
            ammoText.text = currentAmmo + " / " + maxAmmo;
    }
}