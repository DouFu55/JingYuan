using UnityEngine;

public class Billboard : MonoBehaviour
{
    public Camera mainCamera;

    void Update()
    {
        if (mainCamera == null)
        {
            mainCamera = GameObject.Find("/Player/girls/Camera").GetComponent<Camera>();
        }
        transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward,
                        mainCamera.transform.rotation * Vector3.up);
    }
}