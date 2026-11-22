using TMPro;
using UnityEngine;

public class TimerBoard : MonoBehaviour
{
    public enum Mode
    {
        RunningTime,
        FinalTime
    }

    public Mode mode = Mode.RunningTime;

    public TMP_Text valueText;

    void LateUpdate()
    {
        if (valueText == null)
            return;

        var timer = RaceTimer.Instance;
        if (timer == null)
        {
            valueText.text = "--:--.--";
            return;
        }

        switch (mode)
        {
            case Mode.RunningTime:
                valueText.text = timer.state == RaceTimer.RaceState.Running
                    ? RaceTimer.FormatTime(timer.elapsed)
                    : (timer.lastResult > 0f ? RaceTimer.FormatTime(timer.lastResult) : "00:00.00");
                break;

            case Mode.FinalTime:
                valueText.text = timer.lastResult > 0f ? RaceTimer.FormatTime(timer.lastResult) : "--:--.--";
                break;
        }
    }
}
