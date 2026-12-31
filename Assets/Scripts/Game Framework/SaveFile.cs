using System;
using UnityEngine;
using static Cutscene;

[System.Serializable]
public static class SaveFile
{
    private const string KEY_SAVEPOINT = "Save_Point";
    private const string KEY_JUMPAMOUNT = "Jumps";
    private const string KEY_PLAYERLIFE = "Player_Life";
    private const string KEY_LUMS = "Lums";

    private const string KEY_PUZZLE_CAGE = "Puzzle_Cage";
    private const string KEY_PUZZLE_BUTTERFLY = "Puzzle_Butterfly";
    private const string KEY_PUZZLE_STATUE = "Puzzle_Statue";
    private const string KEY_PUZZLE_FLOWER = "Puzzle_Flower";
    private const string KEY_PUZZLE_BOAT = "Puzzle_Boat";
    private const string KEY_PUZZLE_THIEF = "Puzzle_Thief";

    private const string KEY_CUTSCENEPLAYED = "Cutscene";

    [System.Serializable]
    public class Data
    {
        public string savePoint = null;
        public int jumps = -1;
        public int life = -1;
        public int lums = -1;
        public bool[] cutscenesPlayed = null;

        public Data(string savePoint, int jumps, int life, int lums, bool[] cutscenesPlayed)
        {
            this.savePoint = savePoint;
            this.jumps = jumps;
            this.life = life;
            this.lums = lums;
            this.cutscenesPlayed = cutscenesPlayed;
        }
        public Data() 
        {
            Cutscene.CutsceneID[] cutscenes =
            (Cutscene.CutsceneID[])Enum.GetValues(typeof(Cutscene.CutsceneID));

            cutscenesPlayed = new bool[cutscenes.Length];
        }
        public bool IsEmpty ()
        {
            return savePoint.Length == 0;
        }
    }

    public static Data Load (int saveFile)
    {
        Data data = new Data();

        data.savePoint = PlayerPrefs.GetString(saveFile + "_" + KEY_SAVEPOINT, "");

        data.jumps = PlayerPrefs.GetInt(saveFile + "_" + KEY_JUMPAMOUNT, -1);
        data.life = PlayerPrefs.GetInt(saveFile + "_" + KEY_PLAYERLIFE, -1);
        data.lums = PlayerPrefs.GetInt(saveFile + "_" + KEY_LUMS, -1);
        for (int i = 0; i < data.cutscenesPlayed.Length; i++)
            data.cutscenesPlayed[i] = 
                PlayerPrefs.GetInt(saveFile + "_" + KEY_CUTSCENEPLAYED + "_" + i, 0) > 0;

        return data;
    }
    public static void Save (Data data, int saveFile) 
    {
        PlayerPrefs.SetString(saveFile + "_" + KEY_SAVEPOINT, data.savePoint);
        PlayerPrefs.SetInt(saveFile + "_" + KEY_JUMPAMOUNT, data.jumps);
        PlayerPrefs.SetInt(saveFile + "_" + KEY_PLAYERLIFE, data.life);
        PlayerPrefs.SetInt(saveFile + "_" + KEY_LUMS, data.lums);
        for (int i = 0; i < data.cutscenesPlayed.Length; i++)
            PlayerPrefs.SetInt(saveFile + "_" + KEY_CUTSCENEPLAYED + "_" + i, 
                data.cutscenesPlayed[i] ? 1 : 0);
    }
}
