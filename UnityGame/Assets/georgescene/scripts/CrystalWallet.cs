using UnityEngine;
using System.Collections.Generic;

public class CrystalWallet : MonoBehaviour
{
    //Dictionary: key = crystal type (text), value = how many we have (number)
    private Dictionary<string, int> crystals = new Dictionary<string, int>();

    public void AddCrystal(string type)
    {
        if (crystals.ContainsKey(type))
        {
            crystals[type]++;                       //we already have this type, so add one more
        }
        else
        {
            crystals[type] = 1;                     //first crystal of this type
        }
        Debug.Log("Picked up a " + type + " crystal. Total " + type + ": " + crystals[type]);
    }

    void OnGUI()                                    //draws the counts on the screen under the health text
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 24;

        int y = 55;
        foreach (KeyValuePair<string, int> pair in crystals)   //loop through every type we own
        {
            string name = pair.Key.ToLower();       //"Red", "red" and "RED" all count as the same color
            if (name == "red") style.normal.textColor = new Color(1f, 0.4f, 0.4f);
            else if (name == "blue") style.normal.textColor = Color.cyan;
            else style.normal.textColor = Color.white;

            GUI.Label(new Rect(15, y, 400, 35), pair.Key + " crystals: " + pair.Value, style);
            y += 32;
        }
    }
}