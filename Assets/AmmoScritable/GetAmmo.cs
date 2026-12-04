using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class GetAmmo : MonoBehaviour
{
    [SerializeField]
    GameObject[] AmmoTypes;

    [SerializeField] AmmoBagObj currentAmmoBag;
    [SerializeField] AmmoBagObj savedAmmoBag;

    public static GetAmmo Instance;
    private void Start() 
    {
        Instance = null;
        Instance = this;
       lefthand = lefthandobj.GetComponent<IXRSelectInteractor>();
        
        OnSceneReLoad();
    }

    public WeaponClass WeaponClass;

    public GameObject lefthandobj;
    public IXRSelectInteractor lefthand;

    public XRInteractionManager manager;

    [Header("visuals")]
    public TMP_Text text;

    public void GrabAmmo()
    {
        Debug.Log("Runfun");
        if (WeaponClass == null) { return; }
        Debug.Log(currentAmmoBag.inventory.Count);

        if (currentAmmoBag.inventory.Count == 0) { return; }
        for (int i = 0; i < currentAmmoBag.inventory.Count; i++)
        {
            //loop through all the stored magaines untill it fined one that matches the weapons type
            if (currentAmmoBag.inventory[i].Key.GetComponent<Magazine>().Type == WeaponClass.type)
            {
                

                //get
                GameObject newMag = Instantiate(currentAmmoBag.inventory[i].Key);
                newMag.GetComponent<Magazine>().ammo = currentAmmoBag.inventory[i].Value[0];
                newMag.transform.position = lefthand.transform.position;

                updateText();
                //test
                manager.SelectEnter(lefthand, newMag.GetComponent<XRGrabInteractable>());

                //manager.SelectEnter(lefthand, newMag.GetComponent<XRGrabInteractable>());


                //remove the selected mag
                currentAmmoBag.inventory[i].Value.RemoveAt(0);
                //if their are no more mags of this type remove this kvp
                if (currentAmmoBag.inventory[i].Value.Count <= 0 )
                {
                    currentAmmoBag.inventory.RemoveAt(i);
                }


                return;
            }
        }
        Debug.Log("NothingMatching found");
    }

    public void AddMag(Magazine mag)
    {
        Debug.Log("adding Magasine to inventory");
        //no point storing an empty magasine so DESTROY IT!
        if(mag.ammo <= 0)
        {
            Destroy(mag.gameObject);
            return;
        }

        // Magazine newMag = new Magazine() 
        // {ammo = mag.ammo,magSize = mag.ammo,Type = mag.Type,magMask = mag.magMask,bulletObj = mag.bulletObj };
        if (currentAmmoBag.inventory.Count > 0)
        {
            for (int i = 0; i < currentAmmoBag.inventory.Count; i++)
            {
                if (currentAmmoBag.inventory[i].Key == AmmoTypes[mag.ammoIndex])
                {
                    Debug.Log("add to exisitng list");
                    currentAmmoBag.inventory[i].Value.Add(mag.ammo);
                    Destroy(mag.gameObject);
                    updateText();
                    return;
                }

            }
        }

        Debug.Log("add new index");
        KeyValuePair<GameObject, List<uint>> newKVP = new(AmmoTypes[mag.ammoIndex], new List<uint> {mag.ammo});
        currentAmmoBag.inventory.Add(newKVP);
        //currentAmmoBag.inventory.Add(newKVP);
        //if it reaches this code that means the mag type isnt loaded
        updateText();
        Destroy(mag.gameObject);
        //currentAmmoBag.Ammo.Add(mag.Type, mags );

    }
    void updateText()
    {

        float redMag  =0;
        float blueMag =0;
        float Shotgun =0;

        foreach (KeyValuePair<GameObject,List<uint>> kvp in currentAmmoBag.inventory)
        {
            switch (kvp.Key.GetComponent<Magazine>().ammoIndex)
            {
                case 0:
                    redMag = kvp.Value.Count;
                    break;
                case 1:
                    blueMag = kvp.Value.Count;
                    break;
                case 2:
                    Shotgun = kvp.Value.Count;
                    break;
            }

        }

        text.text = $"Red Mag \t: {redMag}\r\nBlue Mag\t: {blueMag}\r\nShotgun\t: {Shotgun}";

    }


    //load last checkpoint
    public void OnSceneReLoad()
    {
        List<KeyValuePair<GameObject, List<uint>>> newInventory = new();
        currentAmmoBag.inventory = null;
        foreach(KeyValuePair<GameObject,List<uint>> I in savedAmmoBag.inventory)
        {
            newInventory.Add(new KeyValuePair<GameObject, List<uint>>(I.Key, I.Value));
        }

        currentAmmoBag.inventory = newInventory;
        updateText();
    }

    //checkpoint
    public void NewSceenLoad()
    {
        List<KeyValuePair<GameObject, List<uint>>> newInventory = new();
        savedAmmoBag.inventory = null;
        foreach (KeyValuePair<GameObject, List<uint>> I in currentAmmoBag.inventory)
        {
            newInventory.Add(new KeyValuePair<GameObject, List<uint>>(I.Key, I.Value));
        }

        savedAmmoBag.inventory = newInventory;

        updateText();
    }
}
