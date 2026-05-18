using UnityEngine;
using PokeREDONE.Core;

namespace PokeREDONE.Overworld
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class OverworldPlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4.5f;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Animator spriteAnimator;
        [SerializeField] private string horizontalAxis = "Horizontal";
        [SerializeField] private string verticalAxis = "Vertical";

        private CharacterController characterController;
        private Vector3 lastFacingDirection = Vector3.forward;
        private bool isFrozen;

        public bool IsFrozen => isFrozen;
        public Vector3 LastFacingDirection => lastFacingDirection;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }
        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterPlayer(this);
                GameManager.Instance.RestorePlayerTransformIfAvailable(transform);
            }
        }

        private void Update()
        {
            if (isFrozen)
            {
                UpdateSpriteDirection(Vector3.zero);
                return;
            }

            Vector3 input = new Vector3(Input.GetAxisRaw(horizontalAxis), 0f, Input.GetAxisRaw(verticalAxis));
            Vector3 movement = Vector3.ClampMagnitude(input, 1f);

            if (movement.sqrMagnitude > 0.001f)
            {
                lastFacingDirection = movement.normalized;
            }

            characterController.SimpleMove(movement * moveSpeed);
            UpdateSpriteDirection(movement);
        }

        public void SetFrozen(bool frozen)
        {
            isFrozen = frozen;
            if (frozen && spriteAnimator != null)
            {
                spriteAnimator.SetFloat("Speed", 0f);
            }
        }

        private void UpdateSpriteDirection(Vector3 movement)
        {
            if (spriteRenderer != null && Mathf.Abs(lastFacingDirection.x) > 0.05f)
            {
                spriteRenderer.flipX = lastFacingDirection.x < 0f;
            }

            if (spriteAnimator == null)
            {
                return;
            }

            spriteAnimator.SetFloat("MoveX", lastFacingDirection.x);
            spriteAnimator.SetFloat("MoveZ", lastFacingDirection.z);
            spriteAnimator.SetFloat("Speed", movement.sqrMagnitude);
        }
    }
}
