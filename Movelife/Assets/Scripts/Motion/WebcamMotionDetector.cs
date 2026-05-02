using System;
using UnityEngine;
using UnityEngine.UI;

namespace Movelife.Motion
{
    public sealed class WebcamMotionDetector : MonoBehaviour
    {
        [Header("Camera")]
        [SerializeField] private RawImage cameraPreview;
        [SerializeField] private bool mirrorPreview = true;
        [SerializeField] private int requestedWidth = 320;
        [SerializeField] private int requestedHeight = 240;
        [SerializeField] private int requestedFps = 30;

        [Header("Motion thresholds")]
        [SerializeField, Range(0.01f, 0.5f)] private float movementThreshold = 0.06f;
        [SerializeField, Range(0.01f, 0.5f)] private float armThreshold = 0.045f;
        [SerializeField, Range(0.01f, 0.5f)] private float runThreshold = 0.08f;
        [SerializeField, Range(0.001f, 0.2f)] private float stillThreshold = 0.02f;
        [SerializeField] private float gestureCooldown = 0.6f;

        private WebCamTexture webcamTexture;
        private Color32[] previousFrame;
        private Color32[] currentFrame;
        private float cooldownTimer;

        public event Action<PlayerMotion> MotionDetected;
        public bool IsReady => webcamTexture != null && webcamTexture.isPlaying && webcamTexture.width > 16;

        private void Start()
        {
            TryStartCamera();
        }

        private void OnDestroy()
        {
            if (webcamTexture != null && webcamTexture.isPlaying)
            {
                webcamTexture.Stop();
            }
        }

        private void Update()
        {
            cooldownTimer -= Time.deltaTime;

            if (!IsReady || !webcamTexture.didUpdateThisFrame)
            {
                return;
            }

            AnalyzeFrame();
        }

        public void TryStartCamera()
        {
            if (WebCamTexture.devices.Length == 0)
            {
                Debug.LogWarning("Movelife: nenhuma webcam encontrada.");
                return;
            }

            webcamTexture = new WebCamTexture(WebCamTexture.devices[0].name, requestedWidth, requestedHeight, requestedFps);
            webcamTexture.Play();

            if (cameraPreview != null)
            {
                cameraPreview.texture = webcamTexture;
                cameraPreview.uvRect = mirrorPreview ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1);
            }
        }

        private void AnalyzeFrame()
        {
            int width = webcamTexture.width;
            int height = webcamTexture.height;
            int frameLength = width * height;

            if (currentFrame == null || currentFrame.Length != frameLength)
            {
                currentFrame = new Color32[frameLength];
                previousFrame = new Color32[frameLength];
                webcamTexture.GetPixels32(previousFrame);
                return;
            }

            webcamTexture.GetPixels32(currentFrame);

            float leftUpper = 0f;
            float rightUpper = 0f;
            float total = 0f;
            int leftUpperCount = 0;
            int rightUpperCount = 0;
            int sampleCount = 0;
            int activeSamples = 0;

            for (int y = 0; y < height; y += 4)
            {
                for (int x = 0; x < width; x += 4)
                {
                    int index = y * width + x;
                    float difference = PixelDifference(currentFrame[index], previousFrame[index]);

                    total += difference;
                    sampleCount++;

                    bool upper = y > height * 0.55f;
                    bool left = x < width * 0.35f;
                    bool right = x > width * 0.65f;

                    if (difference > movementThreshold)
                    {
                        activeSamples++;
                    }

                    if (upper && left)
                    {
                        leftUpper += difference;
                        leftUpperCount++;
                    }
                    else if (upper && right)
                    {
                        rightUpper += difference;
                        rightUpperCount++;
                    }
                }
            }

            Array.Copy(currentFrame, previousFrame, frameLength);

            if (sampleCount == 0)
            {
                return;
            }

            float normalizedTotal = total / sampleCount;
            float activeRatio = activeSamples / (float)sampleCount;
            float leftUpperAverage = leftUpperCount > 0 ? leftUpper / leftUpperCount : 0f;
            float rightUpperAverage = rightUpperCount > 0 ? rightUpper / rightUpperCount : 0f;
            PlayerGesture gesture = PickGesture(leftUpperAverage, rightUpperAverage, normalizedTotal, activeRatio);

            if (gesture == PlayerGesture.None)
            {
                return;
            }

            if (gesture == PlayerGesture.ArmsRaised || gesture == PlayerGesture.Jump)
            {
                if (cooldownTimer > 0f)
                {
                    return;
                }

                cooldownTimer = gestureCooldown;
            }

            MotionDetected?.Invoke(new PlayerMotion(gesture, Mathf.Clamp01(activeRatio * 8f + normalizedTotal)));
        }

        private PlayerGesture PickGesture(float leftUpper, float rightUpper, float totalMovement, float activeRatio)
        {
            bool leftArmRaised = leftUpper > armThreshold;
            bool rightArmRaised = rightUpper > armThreshold;

            if (leftArmRaised && rightArmRaised)
            {
                return PlayerGesture.ArmsRaised;
            }

            if (activeRatio > runThreshold || totalMovement > movementThreshold * 0.75f)
            {
                return PlayerGesture.RunInPlace;
            }

            if (activeRatio < stillThreshold && totalMovement < movementThreshold * 0.35f)
            {
                return PlayerGesture.Still;
            }

            return PlayerGesture.None;
        }

        private static float PixelDifference(Color32 a, Color32 b)
        {
            float r = Mathf.Abs(a.r - b.r);
            float g = Mathf.Abs(a.g - b.g);
            float blue = Mathf.Abs(a.b - b.b);
            return (r + g + blue) / (255f * 3f);
        }
    }
}
