using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class CameraFunction : MonoBehaviour
{
    public float recoilAmount = 2f;
    public float recoilSpeed = 10f;
    public float returnSpeed = 5f;

    public float mouseSensitivity = 100f;
    public float pitchClamp = 90f;

    private float recoilAngle = 0f;
    private float targetRecoil = 0f;
    private float pitch = 0f;

    void Update()
    {
        // Mouse input (vertical only)
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity * Time.deltaTime;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -pitchClamp, pitchClamp);

        // Recoil simulation
        recoilAngle = Mathf.Lerp(recoilAngle, targetRecoil, Time.deltaTime * recoilSpeed);
        targetRecoil = Mathf.Lerp(targetRecoil, 0, Time.deltaTime * returnSpeed);

        float totalPitch = pitch - recoilAngle;
        transform.localRotation = Quaternion.Euler(totalPitch, 0f, 0f);

    }

    public void ApplyRecoilStatsFrom(WeaponStats stats)
    {
        recoilAmount = stats.recoilAmount;
        recoilSpeed = stats.recoilSpeed;
        returnSpeed = stats.returnSpeed;
    }


    public void ApplyRecoil()
    {
        targetRecoil += recoilAmount;
    }
}
