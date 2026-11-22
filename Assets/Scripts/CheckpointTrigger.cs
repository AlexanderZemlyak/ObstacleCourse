using Unity.XR.CoreUtils;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CheckpointTrigger : MonoBehaviour
{
    public enum Kind
    {
        StartGate,
        Checkpoint,
        FinishGate
    }

    public Kind kind = Kind.Checkpoint;

    [Tooltip("Название чекпоинта")]
    public string label = "Чекпоинт";

    void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other) || RaceTimer.Instance == null)
            return;

        switch (kind)
        {
            case Kind.StartGate:
                RaceTimer.Instance.StartRace();
                break;
            case Kind.Checkpoint:
                RaceTimer.Instance.RecordSplit(label);
                break;
            case Kind.FinishGate:
                RaceTimer.Instance.FinishRace();
                break;
        }
    }

    static bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<XROrigin>() != null;
    }
}
