using System.Collections;
using UnityEngine;

public class SceneControllerBasement : SceneController
{
    [SerializeField] Cutscene newGameCutscene;

    public override void OnSceneStart(string fromScene = "")
    {
        base.OnSceneStart(fromScene);

        if (GameplayManager.Instance == null 
            || !GameplayManager.Instance.GetPlayedCutscene(newGameCutscene.cutsceneID))
        {
            newGameCutscene.Play();
        }
    }
}
