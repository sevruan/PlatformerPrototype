using UnityEngine;
using System.Reflection;

public class CameraSetup : MonoBehaviour
{
    public Object virtualCamera;
    public Transform player;

    void Start()
    {
        if (virtualCamera == null || player == null)
        {
            Debug.LogWarning("CameraSetup: не назначены virtualCamera или player");
            return;
        }

        SetCameraTarget("Follow", player);
        SetCameraTarget("LookAt", player);
    }

    void SetCameraTarget(string propertyName, Transform target)
    {
        PropertyInfo property = virtualCamera.GetType().GetProperty(propertyName);

        if (property != null && property.CanWrite)
            property.SetValue(virtualCamera, target);
    }
}
