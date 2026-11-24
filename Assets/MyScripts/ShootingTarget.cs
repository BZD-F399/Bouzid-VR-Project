using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ShootingTarget : MonoBehaviour
{
    [Header("Scoring Centre")]
    [Tooltip("Place this Transform at the centre of the target face.")]
    public Transform scoringCentre;

    [Tooltip("Half-width and half-height of the scoring area, in local units.")]
    public Vector2 scoringRadii = new Vector2(0.25f, 0.35f);

    [Header("Scoring Zones")]
    [Range(0.01f, 1f)] public float bullseyeRadius = 0.12f;
    [Range(0.01f, 1f)] public float innerRadius = 0.30f;
    [Range(0.01f, 1f)] public float middleRadius = 0.55f;
    [Range(0.01f, 1f)] public float outerRadius = 0.80f;

    [Header("Points")]
    public int bullseyePoints = 100;
    public int innerPoints = 75;
    public int middlePoints = 50;
    public int outerPoints = 25;
    public int edgePoints = 10;

    [Header("Falling Physics")]
    public float fallForce = 5f;
    public float spinForce = 2f;
    public float destroyAfterFalling = 5f;

    private Rigidbody targetBody;
    private bool hasFallen;

    private void Awake()
    {
        targetBody = GetComponent<Rigidbody>();
        targetBody.isKinematic = true;
    }

    public void RegisterHit(Vector3 worldHitPoint)
    {
        if (scoringCentre == null)
        {
            Debug.LogWarning("Assign a Scoring Centre to " + name);
            return;
        }

        Vector3 localHit = scoringCentre.InverseTransformPoint(worldHitPoint);

        float x = localHit.x / Mathf.Max(0.001f, scoringRadii.x);
        float y = localHit.y / Mathf.Max(0.001f, scoringRadii.y);
        float distanceFromCentre = Mathf.Sqrt(x * x + y * y);

        int points = CalculatePoints(distanceFromCentre);

        if (RangeGameManager.Instance != null)
            RangeGameManager.Instance.RegisterHit(points);

        if (!hasFallen)
            MakeTargetFall(worldHitPoint);
    }

    private int CalculatePoints(float distance)
    {
        if (distance <= bullseyeRadius) return bullseyePoints;
        if (distance <= innerRadius) return innerPoints;
        if (distance <= middleRadius) return middlePoints;
        if (distance <= outerRadius) return outerPoints;

        // A hit on the target collider but outside the scoring rings.
        return edgePoints;
    }

    private void MakeTargetFall(Vector3 hitPoint)
    {
        hasFallen = true;
        targetBody.isKinematic = false;
        targetBody.useGravity = true;

        // The target's forward direction should point towards the shooter.
        Vector3 backward = -transform.forward;

        targetBody.AddForceAtPosition(
            backward * fallForce,
            hitPoint,
            ForceMode.Impulse);

        targetBody.AddTorque(
            transform.right * spinForce,
            ForceMode.Impulse);

        Destroy(gameObject, destroyAfterFalling);
    }
}
