using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BoardTiltController : MonoBehaviour
{
    [Header("Tilt Settings")]
    [SerializeField] private float maxTiltAngle = 25f;
    [SerializeField] private float tiltSmoothTime = 0.25f;
    [SerializeField] private float maxTiltSpeed = 90f;

    [Header("Phone Calibration")]
    [Tooltip("Accelerometer sensitivity multiplier — higher means a smaller phone tilt is needed for full board tilt")]
    [SerializeField] private float phoneSensitivity = 3f;
    [Tooltip("Delay before calibrating the neutral position, in seconds — lets the sensor warm up after being enabled")]
    [SerializeField] private float phoneCalibrationDelay = 0.3f;

    [Header("Wind (prevents holding the board still)")]
    [Tooltip("Maximum tilt from wind, in degrees")]
    [SerializeField] private float windMaxAngle = 8f;
    [Tooltip("Wind strength right at game start, as a fraction of max — keeps the board drifting from frame one so players can't just hold it flat")]
    [SerializeField, Range(0f, 1f)] private float windStartStrength = 0.4f;
    [Tooltip("Wind change speed — higher values make it drift faster")]
    [SerializeField] private float windFrequency = 0.25f;
    [Tooltip("Seconds since game start for wind strength to reach maximum")]
    [SerializeField] private float windRampDuration = 60f;

    [Header("Board Tilt From Item Impact")]
    [Tooltip("Tilt angle from impact at the start of the game, in degrees")]
    [SerializeField] private float impactStartAngle = 25.5f;
    [Tooltip("Tilt angle from impact once difficulty is fully ramped up, in degrees")]
    [SerializeField] private float impactFinalAngle = 40.5f;
    [Tooltip("Seconds since game start for impact tilt strength to reach maximum")]
    [SerializeField] private float impactRampDuration = 45f;
    [Tooltip("Distance from board center (in units) at which an impact already gives maximum tilt")]
    [SerializeField] private float impactReferenceDistance = 2f;
    [Tooltip("Speed at which the board reaches the impact angle, degrees/sec")]
    [SerializeField] private float impactAttackSpeed = 200f;
    [Tooltip("Maximum accumulated tilt from impacts (excluding player/wind), in degrees")]
    [SerializeField] private float impactMaxAccumulated = 45f;
    [Tooltip("How fast accumulated impact tilt fades back toward neutral, in degrees/sec — prevents impacts from ever creating a permanent one-sided bias")]
    [SerializeField] private float impactDecayRate = 25f;

    [Header("Snap Stop (sudden reversal juice)")]
    [Tooltip("Minimum angular speed (deg/sec), on both the old and new direction, for a direction change to count as a snap reversal — must stay below maxTiltSpeed, since that's the hard cap on how fast the tilt can ever change")]
    [SerializeField] private float snapReversalSpeedThreshold = 45f;
    [Tooltip("How opposite the new tilt direction must be vs the old one to count as a reversal (-1 = exact opposite, 0 = perpendicular)")]
    [SerializeField, Range(-1f, 0f)] private float snapReversalDotThreshold = -0.2f;
    [Tooltip("Minimum seconds between snap-stop triggers")]
    [SerializeField] private float snapCooldown = 0.5f;
    [Tooltip("Small upward hop impulse applied to items when they snap-stop")]
    [SerializeField] private float snapHopImpulse = 1.5f;
    [Tooltip("Seconds an item ignores registering a new board impact right after a snap-stop hop")]
    [SerializeField] private float snapImpactIgnoreDuration = 0.25f;

    private readonly HashSet<FallingItem> itemsOnBoard = new HashSet<FallingItem>();
    private Vector2 prevTiltVelocity;
    private float snapCooldownTimer;

    private Rigidbody rb;
    private float currentAngleX;
    private float currentAngleZ;
    private float angleVelocityX;
    private float angleVelocityZ;
    private float startTime;
    private float windSeedX;
    private float windSeedZ;

    private float impactOffsetX;
    private float impactOffsetZ;
    private float impactVelocityX;
    private float impactVelocityZ;
    private float impactTargetX;
    private float impactTargetZ;

    private Vector2 phoneBaseline;
    private bool phoneBaselineSet;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        startTime = Time.time;
        windSeedX = Random.Range(0f, 1000f);
        windSeedZ = Random.Range(0f, 1000f);

        if (Accelerometer.current != null)
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }
        if (AttitudeSensor.current != null)
        {
            InputSystem.EnableDevice(AttitudeSensor.current);
        }
    }

    public void RegisterItem(FallingItem item) => itemsOnBoard.Add(item);

    public void UnregisterItem(FallingItem item) => itemsOnBoard.Remove(item);

    public void RegisterImpact(Vector3 worldContactPoint, float strength = 1f)
    {
        Vector3 local = transform.InverseTransformPoint(worldContactPoint);

        float normX = Mathf.Clamp(local.x / impactReferenceDistance, -1f, 1f);
        float normZ = Mathf.Clamp(local.z / impactReferenceDistance, -1f, 1f);

        float difficultyT = Mathf.Clamp01((Time.time - startTime) / impactRampDuration);
        float currentImpactAngle = Mathf.Lerp(impactStartAngle, impactFinalAngle, difficultyT);

        impactTargetX = Mathf.Clamp(impactTargetX + normZ * currentImpactAngle * strength, -impactMaxAccumulated, impactMaxAccumulated);
        impactTargetZ = Mathf.Clamp(impactTargetZ - normX * currentImpactAngle * strength, -impactMaxAccumulated, impactMaxAccumulated);
    }

    private void FixedUpdate()
    {
        Vector2 input = GetInputVector();

        float elapsed = Time.time - startTime;
        float windStrength = Mathf.Lerp(windStartStrength, 1f, Mathf.Clamp01(elapsed / windRampDuration));
        float windX = (Mathf.PerlinNoise(windSeedX, Time.time * windFrequency) * 2f - 1f) * windMaxAngle * windStrength;
        float windZ = (Mathf.PerlinNoise(windSeedZ, Time.time * windFrequency) * 2f - 1f) * windMaxAngle * windStrength;

        float targetAngleX = Mathf.Clamp(input.y * maxTiltAngle + windX, -maxTiltAngle, maxTiltAngle);
        float targetAngleZ = Mathf.Clamp(-input.x * maxTiltAngle + windZ, -maxTiltAngle, maxTiltAngle);

        currentAngleX = Mathf.SmoothDampAngle(currentAngleX, targetAngleX, ref angleVelocityX, tiltSmoothTime, maxTiltSpeed, Time.fixedDeltaTime);
        currentAngleZ = Mathf.SmoothDampAngle(currentAngleZ, targetAngleZ, ref angleVelocityZ, tiltSmoothTime, maxTiltSpeed, Time.fixedDeltaTime);

        impactTargetX = Mathf.MoveTowards(impactTargetX, 0f, impactDecayRate * Time.fixedDeltaTime);
        impactTargetZ = Mathf.MoveTowards(impactTargetZ, 0f, impactDecayRate * Time.fixedDeltaTime);

        impactOffsetX = Mathf.SmoothDampAngle(impactOffsetX, impactTargetX, ref impactVelocityX, 0.06f, impactAttackSpeed, Time.fixedDeltaTime);
        impactOffsetZ = Mathf.SmoothDampAngle(impactOffsetZ, impactTargetZ, ref impactVelocityZ, 0.06f, impactAttackSpeed, Time.fixedDeltaTime);

        rb.MoveRotation(Quaternion.Euler(currentAngleX + impactOffsetX, 0f, currentAngleZ + impactOffsetZ));

        DetectSnapReversal();
    }

    private void DetectSnapReversal()
    {
        Vector2 tiltVelocity = new Vector2(angleVelocityX, angleVelocityZ);

        snapCooldownTimer -= Time.fixedDeltaTime;
        if (snapCooldownTimer <= 0f
            && tiltVelocity.magnitude > snapReversalSpeedThreshold
            && prevTiltVelocity.magnitude > snapReversalSpeedThreshold
            && Vector2.Dot(tiltVelocity.normalized, prevTiltVelocity.normalized) < snapReversalDotThreshold)
        {
            foreach (FallingItem item in itemsOnBoard)
            {
                item.SnapStop(snapHopImpulse, snapImpactIgnoreDuration);
            }
            snapCooldownTimer = snapCooldown;
        }

        prevTiltVelocity = tiltVelocity;
    }

    private Vector2 GetInputVector()
    {
        Vector2 input = Vector2.zero;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;

            if (input.sqrMagnitude > 0.01f)
            {
                return input.normalized;
            }
        }

        if (Accelerometer.current != null)
        {
            Vector3 accel = Accelerometer.current.acceleration.ReadValue();

            if (!phoneBaselineSet)
            {
                if (Time.time - startTime >= phoneCalibrationDelay)
                {
                    phoneBaseline = new Vector2(accel.x, accel.y);
                    phoneBaselineSet = true;
                }
            }
            else
            {
                input.x = (accel.x - phoneBaseline.x) * phoneSensitivity;
                input.y = (accel.y - phoneBaseline.y) * phoneSensitivity;
            }
        }

        return Vector2.ClampMagnitude(input, 1f);
    }
}
