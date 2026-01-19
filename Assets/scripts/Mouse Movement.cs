using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    public float MouseSensitivity = 500f;
    float xRotation = 0f;
    float yRotation = 0f;
    public float topclamp = -90f;
    public float bottomclamp = 90f;

    void Start()
    {
        // FIX: Start with cursor UNLOCKED so we can click "Deploy"
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            if (Cursor.lockState != CursorLockMode.None)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            return; // Stop here, don't run the rotation code below
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // --- Normal Mouse Look Logic ---
        float mouseX = Input.GetAxis("Mouse X") * MouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * MouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, topclamp, bottomclamp);

        yRotation += mouseX;
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}