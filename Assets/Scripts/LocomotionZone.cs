using Unity.XR.CoreUtils;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class LocomotionZone : MonoBehaviour
{
    public Behaviour continuousMoveProvider;

    public Behaviour[] grabMoveProviders;

    public bool allowContinuousMove = true;

    public bool allowGrabMove;

    bool m_Active;
    bool m_SavedMoveEnabled;
    bool[] m_SavedGrabEnabled;

    void OnTriggerEnter(Collider other)
    {
        if (IsPlayer(other))
            Apply();
    }

    void OnTriggerExit(Collider other)
    {
        if (IsPlayer(other))
            Restore();
    }

    void OnDisable()
    {
        if (m_Active)
            Restore();
    }

    void Apply()
    {
        if (m_Active)
            return;

        m_Active = true;

        if (continuousMoveProvider != null)
        {
            m_SavedMoveEnabled = continuousMoveProvider.enabled;
            continuousMoveProvider.enabled = allowContinuousMove;
        }

        if (grabMoveProviders != null && grabMoveProviders.Length > 0)
        {
            m_SavedGrabEnabled = new bool[grabMoveProviders.Length];
            for (int i = 0; i < grabMoveProviders.Length; i++)
            {
                if (grabMoveProviders[i] == null)
                    continue;

                m_SavedGrabEnabled[i] = grabMoveProviders[i].enabled;
                grabMoveProviders[i].enabled = allowGrabMove;
            }
        }
    }

    void Restore()
    {
        if (!m_Active)
            return;

        m_Active = false;

        if (continuousMoveProvider != null)
            continuousMoveProvider.enabled = m_SavedMoveEnabled;

        if (grabMoveProviders != null && m_SavedGrabEnabled != null)
        {
            for (int i = 0; i < grabMoveProviders.Length && i < m_SavedGrabEnabled.Length; i++)
            {
                if (grabMoveProviders[i] != null)
                    grabMoveProviders[i].enabled = m_SavedGrabEnabled[i];
            }
        }
    }

    static bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<XROrigin>() != null;
    }
}
