using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class LiquidAnimationController : MonoBehaviour
{
    // --- Public Settings ---
    public LiquidAnimator liquidAnimator;
    [Range(0f, 1f)] public float fillAmount = 0.5f;
    [Range(-90f, 90f)] public float originalInclination = 10f;
    [Range(0f, 90f)] public float maxTiltAmount = 45f; // Adjusted for a more reasonable default

    [Tooltip("Duration in seconds for liquid fill to reach target")]
    public float fillDuration = 0.5f;

    [Tooltip("Duration in seconds for tilt amplitude to decay")]
    public float tiltDuration = 0.8f; // Made slightly longer for a better slosh effect

    [Tooltip("Oscillation frequency of tilt (cycles/sec)")]
    public float tiltSpeed = 1.5f;

    [SerializeField] private Color fillColor = new Color(0.8f, 0.8f, 0.8f);
    [SerializeField] private Color surfaceColor = Color.white;

    // --- Private State Variables ---
    private float currentFill;
    private float previousFillTarget; // Used to detect when 'fillAmount' changes

    // State for tilt decay
    private float initialTiltAmplitude; // The amplitude set at the moment of the fill change
    private float tiltDecayTimer;       // Tracks the progress of the decay

    // State for oscillation
    private float oscillationTimer; // A continuous timer for the sine/cosine wave

    void Start()
    {
        // Initialize state variables
        currentFill = fillAmount;
        previousFillTarget = fillAmount;
        liquidAnimator.SetFill(currentFill);

        // Start with the tilt fully decayed
        tiltDecayTimer = tiltDuration;
        initialTiltAmplitude = 0f;
    }

    void Update()
    {
        // --- 1. Detect Change and Trigger Tilt Impulse ---
        // Check if the public 'fillAmount' property has been changed.
        if (!Mathf.Approximately(fillAmount, previousFillTarget))
        {
            // Calculate the magnitude of the change from the current fill level.
            float fillChangeMagnitude = Mathf.Abs(fillAmount - currentFill);

            // Set the initial amplitude for the new tilt effect.
            // This is the "impulse" that will decay over time.
            // Note: The problematic '* tiltSpeed' is removed, as frequency should not affect amplitude.
            initialTiltAmplitude = maxTiltAmount * fillChangeMagnitude;

            // Reset the decay timer to start the decay process from the beginning.
            tiltDecayTimer = 0f;

            // Update the tracker to the new target.
            previousFillTarget = fillAmount;
        }

        // --- 2. Animate Liquid Fill (Independent from Tilt) ---
        // This logic remains the same, smoothly easing the fill amount.
        if (fillDuration > 0f)
        {
            currentFill = Mathf.Lerp(currentFill, fillAmount, Time.deltaTime / fillDuration);
        }
        else
        {
            currentFill = fillAmount; // Snap instantly if duration is zero
        }
        liquidAnimator.SetFill(currentFill);

        // --- 3. Animate Tilt Decay (Independent from Fill) ---
        float currentTiltAmplitude = 0f;
        if (tiltDecayTimer < tiltDuration)
        {
            // Increment the decay timer.
            tiltDecayTimer += Time.deltaTime;

            // Calculate decay progress from 0 to 1.
            float decayProgress = Mathf.Clamp01(tiltDecayTimer / tiltDuration);

            // Linearly decrease the amplitude from its initial value to zero.
            // For a smoother decay, you could use an ease-out curve, e.g., (1 - progress * progress).
            currentTiltAmplitude = initialTiltAmplitude * (1f - decayProgress);
        }

        // --- 4. Apply Oscillation ---
        // The oscillation continues independently, modulated by the current (decaying) amplitude.
        oscillationTimer += Time.deltaTime;
        float angle = oscillationTimer * 2f * Mathf.PI * tiltSpeed;

        float tiltX = Mathf.Sin(-angle) * currentTiltAmplitude + originalInclination;
        float tiltY = Mathf.Cos(angle) * currentTiltAmplitude;

        liquidAnimator.SetInclination(tiltX, tiltY);

        liquidAnimator.SetFillColor(fillColor);
        liquidAnimator.SetSurfaceColor(surfaceColor);
    }
}