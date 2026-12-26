using UnityEngine;

/// <summary>Visual rotor spin. Assign rotor transforms and their spin directions.</summary>
public class RotorVisualAnimator : MonoBehaviour
{
    [System.Serializable]
    public class Rotor
    {
        public Transform transform;
        public Vector3 localAxis = Vector3.up;
        public float degreesPerSecond = 1200f;
        public bool reverse;
    }

    [SerializeField] private Rotor[] rotors;
    [SerializeField] private bool spinOnlyWhenActive = true;
    [SerializeField] private Rigidbody aircraftBody;
    [SerializeField, Min(0f)] private float minimumSpeedToSpin = 0.5f;

    private void Update()
    {
        bool active = !spinOnlyWhenActive ||
            (aircraftBody != null && aircraftBody.velocity.sqrMagnitude >
             minimumSpeedToSpin * minimumSpeedToSpin);

        if (!active || rotors == null) return;

        foreach (Rotor rotor in rotors)
        {
            if (rotor == null || rotor.transform == null) continue;
            Vector3 axis = rotor.localAxis.sqrMagnitude > 0.001f
                ? rotor.localAxis.normalized : Vector3.up;
            float direction = rotor.reverse ? -1f : 1f;
            rotor.transform.Rotate(axis, rotor.degreesPerSecond * direction * Time.deltaTime,
                Space.Self);
        }
    }
}
