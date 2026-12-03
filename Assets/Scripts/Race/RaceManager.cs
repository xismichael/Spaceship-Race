using System.Collections;
using UnityEngine;

/// <summary>
/// Controls one race: a countdown, the timed run from the start gate to the
/// finish gate, and the stop at the end.
/// </summary>
public class RaceManager : MonoBehaviour
{
    public enum RaceState { Countdown, Racing, Finished }

    [Header("Scene objects")]
    public ShipController ship;

    [Header("Countdown")]
    [Tooltip("Number of counts before the ship starts.")]
    public int countdownFrom = 3;
    [Tooltip("Seconds for each count.")]
    public float secondsPerCount = 1f;

    [Header("HUD")]
    public TMPro.TMP_Text timerText;
    public TMPro.TMP_Text messageText;

    public RaceState State { get; private set; } = RaceState.Countdown;
    /// <summary>True between the start gate and the finish gate.</summary>
    public bool TimerRunning { get; private set; }
    /// <summary>Race time in seconds.</summary>
    public float ElapsedTime { get; private set; }
    /// <summary>Number of obstacle hits in this race.</summary>
    public int HitCount { get; private set; }
    /// <summary>Number of boost rings used in this race.</summary>
    public int BoostCount { get; private set; }

    /// <summary>Raised one time at the finish gate, with the final time in seconds.</summary>
    public event System.Action<float> RaceFinished;

    void OnEnable()
    {
        if (ship == null) return;
        ship.HitTaken += CountHit;
        ship.BoostStarted += CountBoost;
    }

    void OnDisable()
    {
        if (ship == null) return;
        ship.HitTaken -= CountHit;
        ship.BoostStarted -= CountBoost;
    }

    void CountHit() => HitCount++;

    void CountBoost() => BoostCount++;

    void Start()
    {
        if (ship != null) ship.engineOn = false;
        ShowTime();
        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        for (int count = countdownFrom; count > 0; count--)
        {
            SetMessage(count.ToString());
            yield return new WaitForSeconds(secondsPerCount);
        }

        State = RaceState.Racing;
        if (ship != null) ship.engineOn = true;
        SetMessage("GO!");
        yield return new WaitForSeconds(secondsPerCount);
        if (State == RaceState.Racing) SetMessage("");
    }

    void Update()
    {
        if (!TimerRunning) return;
        ElapsedTime += Time.deltaTime;
        ShowTime();
    }

    /// <summary>Called by a gate when the ship goes through it.</summary>
    public void GatePassed(Gate.GateType type)
    {
        if (State != RaceState.Racing) return;

        if (type == Gate.GateType.Start && !TimerRunning && ElapsedTime == 0f)
        {
            TimerRunning = true;
        }
        else if (type == Gate.GateType.Finish && TimerRunning)
        {
            TimerRunning = false;
            State = RaceState.Finished;
            if (ship != null) ship.engineOn = false;
            ShowTime();
            SetMessage("FINISH!");
            RaceFinished?.Invoke(ElapsedTime);
        }
    }

    /// <summary>Formats seconds as minutes, seconds, and hundredths: 1:07.42.</summary>
    public static string FormatTime(float seconds)
    {
        int hundredths = Mathf.FloorToInt(seconds * 100f);
        return string.Format("{0}:{1:00}.{2:00}", hundredths / 6000, hundredths / 100 % 60, hundredths % 100);
    }

    void ShowTime()
    {
        if (timerText != null) timerText.text = FormatTime(ElapsedTime);
    }

    void SetMessage(string message)
    {
        if (messageText != null) messageText.text = message;
    }
}
