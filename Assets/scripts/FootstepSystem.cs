using UnityEngine;

public class FootstepSystem : MonoBehaviour
{
    public AudioSource footstepSource;

    // --- WALKING SETTINGS ---
    public AudioClip walkSound;      // Normal walk sound
    public float walkStepSpeed = 0.5f; // Time between steps (0.5s)

    // --- RUNNING SETTINGS ---
    public AudioClip runSound;       // Running sound (New slot)
    public float runStepSpeed = 0.30f; // Faster steps (0.3s)

    private CharacterController controller;
    private float nextStepTime = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (footstepSource == null)
            footstepSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Check input
        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        bool isMoving = (inputX != 0 || inputZ != 0);

        if (controller.isGrounded && isMoving)
        {
            // Check if player is Running (Left Shift)
            bool isRunning = Input.GetKey(KeyCode.LeftShift);

            // Decide Speed (Interval)
            float currentInterval = isRunning ? runStepSpeed : walkStepSpeed;

            // Timer Check
            if (Time.time >= nextStepTime)
            {
                // Decide Sound
                AudioClip clipToPlay = isRunning ? runSound : walkSound;

                PlayFootstep(clipToPlay);
                nextStepTime = Time.time + currentInterval;
            }
        }
    }

    void PlayFootstep(AudioClip clip)
    {
        if (footstepSource != null && clip != null)
        {
            // Random pitch for variety
            footstepSource.pitch = Random.Range(0.8f, 1.1f);
            footstepSource.PlayOneShot(clip);
        }
    }
}