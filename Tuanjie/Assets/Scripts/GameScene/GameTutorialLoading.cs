using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameTutorialLoading : MonoBehaviour
{
    bool modeCorrect=false;
    bool stageFinish=false;
    bool doOnce = false;
    public int gameStage = 0;
    public ContourData contour;
    public Text hintText;
    public WorldCanvasObjectControl worldCanvasControl;
    public GameObject Player;
    public GameObject PlayerMovement;
    public TiggerDetect DetactLine;
    public ButtonCheck ButtonCheck;

    void Start()
    {
        contour = FindAnyObjectByType<ContourData>();
        Debug.Log("aaa");
        //
        if (contour != null)
        {
            contour.setContourData("A1", "PMC18267R9", "HKG/C", "T/735");
            contour.updateData();
        }
        stageFinish = false;
        //
        if (GameManager.GameMode== "Tutorial" && GameManager.GameLevel == "Loading")
        {
            modeCorrect = true;
            //contour = FindAnyObjectByType<ContourData>();
            //contour.setContourData("A1", "PMC18267R9", "HKG/C", "T/735");
        }
    }



    void Update()
    { 
        if (gameStage == 0 && modeCorrect && MoveAnim.animDone) {
            stageFinish = true;
        }
        if (gameStage == 1 && modeCorrect)
        {
            Stage1();
        }
        if (gameStage == 2 && modeCorrect) {
            Stage2();
        }
        if (gameStage == 3 && modeCorrect)
        {
            Stage3();
        }
        if (gameStage == 4 && modeCorrect)
        {
            Stage4();
        }
        if (gameStage == 5 && modeCorrect)
        {
            Stage5();
        }

        CheckStageFinish();
    }
    public void CheckStageFinish()
    {
        if (stageFinish)
        {
            stageFinish = false;
            gameStage++;
            doOnce = false;
        }
    }

    public void ChangeHintText(string txt)
    {
        hintText.text = txt;
    }
    public void Stage1()
    {
        if (!doOnce)
        {
            PlayerMovement.SetActive(true);
            ChangeHintText("Walk over and check the PMC number of the contour");
            worldCanvasControl.ControlWorldObj("On", 1);
            doOnce = true;
            
        }
        if (DetactLine.playerDetact) {
            stageFinish = true;
            worldCanvasControl.ControlWorldObj("Off", 1);
        }
    }

    public void Stage2()
    {
        if (!doOnce)
        {
            ChangeHintText("Press the SYSTEM POWER button to turn on the operating system");
            worldCanvasControl.ControlWorldObj("On", 2);
            doOnce = true;
        }
        if (ButtonCheck.systemPowerButton)
        {
            stageFinish = true;
            worldCanvasControl.ControlWorldObj("Off", 2);
        }
    }

    public void Stage3()
    {
        if (!doOnce)
        {
            ChangeHintText("Press the ZONE SELECT button to next step");
            worldCanvasControl.ControlWorldObj("On", 3);
            doOnce = true;
        }
        if (ButtonCheck.zoneSelectButton)
        {
            stageFinish = true;
            worldCanvasControl.ControlWorldObj("Off", 3);
        }
    }

    public void Stage4()
    {
        if (!doOnce)
        {
            ChangeHintText("Now is loading session, so press the LOAD button the select loading mode");
            worldCanvasControl.ControlWorldObj("On", 4);
            doOnce = true;
        }
        if (ButtonCheck.load_upButton)
        {
            stageFinish = true;
            worldCanvasControl.ControlWorldObj("Off", 4);
        }
    }

    public void Stage5()
    {
        if (!doOnce)
        {
            ChangeHintText("Press the LOAD button to select loading mode");
            worldCanvasControl.ControlWorldObj("On", 5);
            doOnce = true;
        }
        if (ButtonCheck.load_downButton)
        {
            stageFinish = true;
            worldCanvasControl.ControlWorldObj("Off", 5);
        }
    }
}
