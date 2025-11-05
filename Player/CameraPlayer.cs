using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CameraPlayer : MonoBehaviour
{
    public Transform target;
    [SerializeField]private float cameraSpeed;
    [SerializeField] private Vector3 offest = new Vector3(0f, 0f, -10f);
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds; 
    [SerializeField] private Vector2 maxBounds;

    void LateUpdate()
    {
        if(target == null)
        {
            return;
        }
        Vector3 targetPosition = target.position + offest;
        Vector3 cameraPosition = Vector3.Lerp(transform.position, targetPosition, cameraSpeed * Time.deltaTime * 60);

        if(useBounds)
        {
            cameraPosition.x = Mathf.Clamp(cameraPosition.x, minBounds.x, maxBounds.x);
            cameraPosition.y = Mathf.Clamp(cameraPosition.y, minBounds.y, maxBounds.y);
        }
        transform.position = cameraPosition;
    }
    private void OnDrawGizmosSelected()
    {
        if (useBounds)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube((minBounds + maxBounds) / 2, maxBounds - minBounds);
        }
    }
}
