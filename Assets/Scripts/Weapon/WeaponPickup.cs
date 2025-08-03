using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    public GameObject weaponPrefab;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            WeaponStats stats = weaponPrefab.GetComponent<WeaponStats>();

            CameraFunction camFunc = other.GetComponentInChildren<CameraFunction>();
            if (camFunc != null)
            {
                camFunc.ApplyRecoilStatsFrom(stats);
                Debug.Log($"Applied recoil from {stats.weaponName}");
            }
            Destroy(gameObject);
        }
    }
}
