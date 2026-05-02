using Movelife.Core;
using Movelife.Motion;
using UnityEngine;

namespace Movelife.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class AvatarMovementController : MonoBehaviour
    {
        [SerializeField] private WebcamMotionDetector motionDetector;
        [SerializeField] private float laneDistance = 2.3f;
        [SerializeField] private float laneMoveSpeed = 8f;
        [SerializeField] private float slowSpeed = 0.15f;
        [SerializeField] private float walkingSpeed = 1.4f;
        [SerializeField] private float runningSpeed = 3.4f;
        [SerializeField] private float speedChangeRate = 2.5f;
        [SerializeField] private float jumpForce = 6.2f;
        [SerializeField] private Transform groundCheck;
        [SerializeField] private LayerMask groundMask = -1;

        private Rigidbody body;
        private int lane;
        private float targetForwardSpeed;
        private float currentForwardSpeed;

        public float CurrentForwardSpeed => currentForwardSpeed;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.freezeRotation = true;
            targetForwardSpeed = walkingSpeed;
            currentForwardSpeed = walkingSpeed;
        }

        private void OnEnable()
        {
            if (motionDetector != null)
            {
                motionDetector.MotionDetected += HandleMotion;
            }
        }

        private void OnDisable()
        {
            if (motionDetector != null)
            {
                motionDetector.MotionDetected -= HandleMotion;
            }
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
            {
                body.velocity = new Vector3(0f, body.velocity.y, 0f);
                return;
            }

            currentForwardSpeed = Mathf.Lerp(currentForwardSpeed, targetForwardSpeed, speedChangeRate * Time.fixedDeltaTime);
            float targetX = lane * laneDistance;
            float nextX = Mathf.Lerp(body.position.x, targetX, laneMoveSpeed * Time.fixedDeltaTime);
            Vector3 velocity = body.velocity;
            velocity.x = (nextX - body.position.x) / Time.fixedDeltaTime;
            velocity.z = CurrentForwardSpeed;
            body.velocity = velocity;
        }

        private void HandleMotion(PlayerMotion motion)
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
            {
                return;
            }

            switch (motion.Gesture)
            {
                case PlayerGesture.Still:
                    targetForwardSpeed = slowSpeed;
                    break;
                case PlayerGesture.LeftArmRaised:
                    lane = Mathf.Max(-1, lane - 1);
                    break;
                case PlayerGesture.RightArmRaised:
                    lane = Mathf.Min(1, lane + 1);
                    break;
                case PlayerGesture.ArmsRaised:
                case PlayerGesture.Jump:
                    targetForwardSpeed = walkingSpeed;
                    TryJump();
                    break;
                case PlayerGesture.RunInPlace:
                    targetForwardSpeed = Mathf.Lerp(walkingSpeed, runningSpeed, motion.Intensity);
                    break;
            }
        }

        private void TryJump()
        {
            if (!IsGrounded())
            {
                return;
            }

            body.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        }

        private bool IsGrounded()
        {
            Vector3 checkPosition = groundCheck != null ? groundCheck.position : transform.position + Vector3.down * 0.9f;
            return Physics.CheckSphere(checkPosition, 0.22f, groundMask, QueryTriggerInteraction.Ignore);
        }
    }
}
