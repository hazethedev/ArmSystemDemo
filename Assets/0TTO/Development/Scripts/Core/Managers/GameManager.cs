using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Linq;

[DefaultExecutionOrder(-5)]
public class GameManager : Singleton<GameManager>
{
    public int Level { get; private set; } = 1;
    [field: SerializeField] public GameState State { get; private set; }
    public int CurrentMoney = 0;
    public int MoneyEarnedInLevel = 0;
    public int Multiplier = 1;

    private IPausable[] m_Pausables;

    [field: SerializeField] public List<IncrementalBase> Incrementals { get; private set; }

    [field: SerializeField] public InGameEventChannel InGameEventChannel { get; private set; }

    private void Start()
    {
        HandleSettings();
        HandleData();
        StartGame();

        Taptic.Heavy();

        StartCoroutine(GetPausables());
    }

    private void HandleData()
    {
        Level = JSONDataManager.Instance.Data.InGameLevel;
        CurrentMoney = JSONDataManager.Instance.Data.TotalMoney;

        JSONDataManager.Instance
            .Data
            .IncrementalLevels
            .ForEach(levelData =>
            {
                IncrementalBase inc = Incrementals.Find(inc => inc.Type == levelData.Type);
                if (inc) inc.Initialize(levelData.Level);
            });
    }

    public int GetIncrementalValueInt(IncrementalType type)
    {
        IncrementalBase inc = Incrementals.Find(inc => inc.Type == type);
        return inc.GetIntValue(inc.Level);
    }

    public float GetIncrementalValueFloat(IncrementalType type)
    {
        IncrementalBase inc = Incrementals.Find(inc => inc.Type == type);
        return inc.GetFloatValue(inc.Level);
    }

    public void StartLevel()
    {
        ChangeState(GameState.Playing);
        //ElephantSDK.Elephant.LevelStarted(JSONDataManager.Instance.data.InGameLevel);
        //InputManager.Instance.isActive = true;
        InGameEventChannel.RaiseLevelStartedEvent();

        Taptic.Light();
    }

    private void StartGame()
    {
        InGameEventChannel.RaiseGameStartedEvent();
        ChangeState(GameState.Started);
    }

    public void NextLevel()
    {
        DOTween.KillAll();

        //ElephantSDK.Elephant.LevelCompleted(JSONDataManager.Instance.data.InGameLevel);
        JSONDataManager.Instance.Data.InGameLevel++;

        if (JSONDataManager.Instance.Data.InGameLevel >= SceneManager.sceneCountInBuildSettings - 1)
        {
            int selectedLevel = UnityEngine.Random.Range(2, SceneManager.sceneCountInBuildSettings);
            JSONDataManager.Instance.Data.SceneIndex = selectedLevel;

            SceneManager.LoadScene(selectedLevel);
        }
        else
        {
            JSONDataManager.Instance.Data.SceneIndex++;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        JSONDataManager.Instance.SaveData();
    }

    public void EndLevel(bool success = true)
    {
        if (State == GameState.Ended)
            return;

        ChangeState(GameState.Ended);

        if (success)
        {
            InGameEventChannel.RaiseLevelAccomplishedEvent();
            //ElephantSDK.Elephant.LevelCompleted(JSONDataManager.Instance.data.InGameLevel);
        }
        else
        {
            InGameEventChannel.RaiseLevelFailedEvent();
            //ElephantSDK.Elephant.LevelFailed(JSONDataManager.Instance.data.InGameLevel);
        }
    }

    public void RestartLevel()
    {
        DOTween.KillAll();
        //ElephantSDK.Elephant.LevelFailed(JSONDataManager.Instance.data.InGameLevel);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseGame(bool selectionPause)
    {
        if (State == GameState.Paused)
        {
            foreach (IPausable pauseable in m_Pausables) pauseable.Resume();

            ChangeState(GameState.Playing);
        }
        else if (State == GameState.Playing || State == GameState.Started)
        {
            foreach (IPausable pauseable in m_Pausables) pauseable.Pause();

            ChangeState(GameState.Paused);
        }
    }

    public void ChangeState(GameState state)
    {
        if (State == state) return;

        GameState previousState = State;
        State = state;
        InGameEventChannel.RaiseGameStateChangedEvent(new GameStateChangedEventArgs(previousState, State));
    }

    public void UpdateMoney(int amount)
    {
        CurrentMoney += amount;
        JSONDataManager.Instance.Data.TotalMoney = CurrentMoney;
        JSONDataManager.Instance.SaveData();

        if (amount > 0)
        {
            MoneyEarnedInLevel += amount;
        }

        InGameEventChannel.RaiseMoneyUpdatedEvent(amount);
    }

    private void OnDisable() => JSONDataManager.Instance.SaveData();

    private void HandleSettings()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
        DOTween.useSafeMode = false;
        DOTween.SetTweensCapacity(750, 125);
        Input.multiTouchEnabled = false;
    }

    private IEnumerator GetPausables()
    {
        yield return Utils.GetWaitForSeconds(.1f);

        m_Pausables = FindObjectsOfType<MonoBehaviour>(true).OfType<IPausable>().ToArray();
    }
}

public enum GameState
{
    None,
    Started,
    Playing,
    Paused,
    Ended,
}