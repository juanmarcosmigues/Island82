using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance { get; private set; }

    public SingletonGameObject singletonComponent;

    public int playerCurrency;
    public int playerLife;
    public int playerJumps;
    public float runTime;
    public Dictionary<Cutscene.CutsceneID, bool> cutscenesPlayed =  new();

    public SaveFile.Data lastSave;

    public event System.Action<int> OnAddCoins;
    public event System.Action<int> OnPlayerHurt;
    public event System.Action OnPlayerDie;
    private void Awake()
    {
        if (singletonComponent.queuedToBeDestroyed) return;

        Instance = this;
    }
    public int GetRuntime()
    {
        return Mathf.FloorToInt(runTime);
    }
    public void PlayerHurt(int damage)
    {
        playerLife = playerLife - damage;
        OnPlayerHurt?.Invoke(damage);
    }
    public void PlayerDie ()
    {
        playerLife = 0;
        OnPlayerDie?.Invoke();

        StartCoroutine(Sequence());

        IEnumerator Sequence ()
        {
            if (EnemyHand.Instance != null && EnemyHand.Instance.Grabbing)
            {
                yield break;
            }

            yield return new WaitForSeconds(3f);

            GameOver();
        }
    }
    public void PlayerJump ()
    {
        playerJumps++;
    }

    public void SetPlayedCutscene (Cutscene.CutsceneID cutsceneID)
    {
        int index = (int)cutsceneID;

        if (index <= 0)
            return;

        if (!cutscenesPlayed.ContainsKey(cutsceneID))
            cutscenesPlayed.Add(cutsceneID, false);

        cutscenesPlayed[cutsceneID] = true;
    }

    public bool GetPlayedCutscene (Cutscene.CutsceneID cutsceneID)
    {
        int index = (int)cutsceneID;

        if (index <= 0)
            return false;

        if (!cutscenesPlayed.ContainsKey(cutsceneID))
            return false;

        return cutscenesPlayed[cutsceneID];
    }

    public void GameOver ()
    {
        SceneTransitioner.LoadScene(GameDefinitions.SCENE_GAMEOVER, GameDefinitions.PickColor(0), 1, 1, 1);
    }
    public void VoidOut ()
    {
        SceneTransitioner.ReloadScene(GameDefinitions.PickColor(0), 1, 1, 1);
    }
    public void HandEndGrab()
    {
        if (playerLife > 0)
        {
            VoidOut();
        }
        else
        {
            GameOver();
        }
    }
    public void AddCoins (int amount)
    {
        playerCurrency += amount;
        OnAddCoins?.Invoke(amount);
    }

    public void GoToMainMenu()
    {
        SceneTransitioner.LoadScene(GameDefinitions.SCENE_TITLESCREEN, 1, 1, 1);
    }

    public void SaveGame (string savePoint, int saveFile)
    {     
        Cutscene.CutsceneID[] cutscenes =
            (Cutscene.CutsceneID[])Enum.GetValues(typeof(Cutscene.CutsceneID));

        bool[] cutscenesPlayedData = new bool[cutscenes.Length];
        for (int i = 0; i < cutscenes.Length; i++)
        {
            Cutscene.CutsceneID c = cutscenes[i];
            cutscenesPlayedData[i] = 
                cutscenesPlayed.ContainsKey(c) ? cutscenesPlayed[c] : false;
        }

        SaveFile.Data d = new SaveFile.Data(savePoint, playerJumps, playerLife, playerCurrency, cutscenesPlayedData);
        SaveFile.Save(d, saveFile);
    }
    public SaveFile.Data LoadGame (int saveFile)
    {
        SaveFile.Data d = SaveFile.Load(saveFile);

        if (d.IsEmpty())
        {
            d = NewGame();
        }

        lastSave = d;

        playerJumps = d.jumps;
        playerLife = d.life;
        playerCurrency = d.lums;

        Cutscene.CutsceneID[] cutscenes = 
            (Cutscene.CutsceneID[])Enum.GetValues(typeof(Cutscene.CutsceneID));

        for (int i = 0; i < cutscenes.Length; i++)
        {
            Cutscene.CutsceneID c = cutscenes[i];
            cutscenesPlayed.Add(c, d.cutscenesPlayed[i]);
        }

        return d;
    }
    public SaveFile.Data NewGame ()
    {
        SaveFile.Data d = new SaveFile.Data();

        d.life = GameDefinitions.PLAYER_MAX_LIFE;
        d.savePoint = "Null";
        d.jumps = 0;
        d.lums = 0;

        Cutscene.CutsceneID[] cutscenes =
            (Cutscene.CutsceneID[])Enum.GetValues(typeof(Cutscene.CutsceneID));
        d.cutscenesPlayed = new bool[cutscenes.Length];

        return d;
    }

}
