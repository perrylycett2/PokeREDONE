using UnityEngine;

namespace PokeREDONE.Presentation
{
    /// <summary>
    /// Keeps pixel-art sprites camera-facing in a 3D world while preserving an upright vertical axis.
    /// </summary>
    public sealed class BillboardSpriteController : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private bool lockToYAxis = true;
        [SerializeField] private bool faceCameraForward = true;

        private void LateUpdate()
        {
            Camera cameraToFace = targetCamera != null ? targetCamera : Camera.main;
            if (cameraToFace == null)
            {
                return;
            }

            Vector3 direction = transform.position - cameraToFace.transform.position;
            if (lockToYAxis)
            {
                direction.y = 0f;
            }

            if (direction.sqrMagnitude < 0.001f)
            {
                return;
            }

            Quaternion lookRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            transform.rotation = faceCameraForward ? lookRotation : lookRotation * Quaternion.Euler(0f, 180f, 0f);
        }
    }
}
