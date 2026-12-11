using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AmmoUI : MonoBehaviour
{
    public Text ammoText; // assign in Inspector

    public void UpdateAmmo(int currentAmmo)
    {
        if (ammoText != null)
        {
            ammoText.text = "Bullets: " + currentAmmo;
        }
    }
}

