using System;
using System.Collections.Generic;
using UnityEngine;

public class RaceTimer : MonoBehaviour
{
    public enum RaceState
    {
        Idle,
        Running,
        Finished
    }

    public static RaceTimer Instance { get; private set; }

    public RaceState state { get; private set; } = RaceState.Idle;

    public float elapsed { get; private set; }

    public float lastResult { get; private set; }

    readonly List<KeyValuePair<string, float>> m_Splits = new List<KeyValuePair<string, float>>();
    public IReadOnlyList<KeyValuePair<string, float>> splits => m_Splits;

    public event Action raceStarted;
    public event Action<string, float> splitRecorded;
    public event Action<float> raceFinished;

    float m_StartTime;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Update()
    {
        if (state == RaceState.Running)
            elapsed = Time.time - m_StartTime;
    }

    public void StartRace()
    {
        m_Splits.Clear();
        m_StartTime = Time.time;
        elapsed = 0f;
        state = RaceState.Running;
        Debug.Log("[RaceTimer] Старт таймера");
        raceStarted?.Invoke();
    }

    public void RecordSplit(string label)
    {
        if (state != RaceState.Running)
            return;

        m_Splits.Add(new KeyValuePair<string, float>(label, elapsed));
        Debug.Log($"[RaceTimer] {label}: {FormatTime(elapsed)}");
        splitRecorded?.Invoke(label, elapsed);
    }

    public void FinishRace()
    {
        if (state != RaceState.Running)
            return;

        lastResult = elapsed;
        state = RaceState.Finished;
        Debug.Log($"[RaceTimer] Финиш: {FormatTime(lastResult)}");
        raceFinished?.Invoke(lastResult);
    }

    public void ResetRace()
    {
        state = RaceState.Idle;
        elapsed = 0f;
        m_Splits.Clear();
    }

    public static string FormatTime(float seconds)
    {
        if (seconds < 0f)
            seconds = 0f;

        int minutes = (int)(seconds / 60f);
        float rest = seconds - minutes * 60f;
        return $"{minutes:00}:{rest:00.00}";
    }
}
