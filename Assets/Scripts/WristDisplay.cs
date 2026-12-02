using UnityEngine;
using UnityEngine.XR;

public class WristDisplay : MonoBehaviour
{
    public enum VisibilityMode
    {
        ButtonOnly,
        FacingOnly,
        ButtonAndFacing
    }

    public CanvasGroup canvasGroup;

    public Transform headTransform;

    public VisibilityMode mode = VisibilityMode.ButtonAndFacing;

    [Range(0f, 1f)] public float showThreshold = 0.6f;

    [Range(0f, 1f)] public float hideThreshold = 0.35f;

    public float fadeSpeed = 8f;

    bool m_ToggledOn = true;
    bool m_FacingVisible = true;
    bool m_WasPrimaryPressed;
    CanvasGroup m_Group;

    void Awake()
    {
        m_Group = canvasGroup != null ? canvasGroup : GetComponent<CanvasGroup>();
        if (m_Group == null)
            m_Group = gameObject.AddComponent<CanvasGroup>();
    }

    void Start()
    {
        if (headTransform == null && Camera.main != null)
            headTransform = Camera.main.transform;
    }

    void Update()
    {
        UpdateButtonInput();
        UpdateFacing();

        bool visible;
        switch (mode)
        {
            case VisibilityMode.ButtonOnly:
                visible = m_ToggledOn;
                break;
            case VisibilityMode.FacingOnly:
                visible = m_FacingVisible;
                break;
            default:
                visible = m_ToggledOn && m_FacingVisible;
                break;
        }

        m_Group.alpha = Mathf.MoveTowards(m_Group.alpha, visible ? 1f : 0f, fadeSpeed * Time.deltaTime);
        m_Group.blocksRaycasts = visible;
        m_Group.interactable = visible;
    }

    void UpdateButtonInput()
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (!device.isValid)
            return;

        if (device.TryGetFeatureValue(CommonUsages.primaryButton, out bool primary))
        {
            if (primary && !m_WasPrimaryPressed)
                m_ToggledOn = !m_ToggledOn;
            m_WasPrimaryPressed = primary;
        }

        if (device.TryGetFeatureValue(CommonUsages.secondaryButton, out bool secondary) && secondary)
            m_ToggledOn = true;
    }

    void UpdateFacing()
    {
        if (headTransform == null)
        {
            m_FacingVisible = true;
            return;
        }

        Vector3 toHead = headTransform.position - transform.position;
        if (toHead.sqrMagnitude < 0.0001f)
        {
            m_FacingVisible = true;
            return;
        }

        float facing = Vector3.Dot(-transform.forward, toHead.normalized);

        if (facing >= showThreshold)
            m_FacingVisible = true;
        else if (facing <= hideThreshold)
            m_FacingVisible = false;
    }
}
