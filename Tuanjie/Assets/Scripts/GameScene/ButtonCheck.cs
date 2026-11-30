using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonCheck : MonoBehaviour
{
    public bool systemPowerButton;
    public bool zoneSelectButton;
    public bool load_upButton;
    public bool load_downButton;

    public void PressSystemPowerButton() {
        systemPowerButton = true;
    }

    public void PressZoneSelectButton() {
        zoneSelectButton = true;
    }

    public void PressLoad_upButton() {
        load_upButton = true;
    }

    public void PressLoad_downButton() {
        load_downButton = true;
    }
}
