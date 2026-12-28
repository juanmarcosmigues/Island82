using System.Collections;
using UnityEngine;

public class NewGameCutscene : Cutscene
{
    protected override IEnumerator CustomCutscene()
    {
        UIHud.Instance.gameObject.SetActive(false);

        yield return new WaitForSeconds(1);

        UIDialogueBox.Instance.Show(
            (header: "Maca:", body: "Taru are you coming?"),
            (header: "Maca:", body: "Ronnie made cookies, I’ll save you some. Meet us at the watchtower.")
            );

        UIHud.Instance.gameObject.SetActive(true);
    }
}
