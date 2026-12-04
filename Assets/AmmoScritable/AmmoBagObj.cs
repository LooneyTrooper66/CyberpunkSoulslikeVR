using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "AmmoBagObj", menuName = "Scriptable Objects/AmmoBagObj")]
public class AmmoBagObj : ScriptableObject
{
    //public Dictionary<WeaponClass.WeaponType, List<Magazine>> Ammo;

    //list of weapon types and then a list of the magazise for each type
    //public List<KeyValuePair<WeaponClass.WeaponType, List<Magazine>>> inventory;


    //key = prefab variant and value is a list of the ammo in each one

    public List<KeyValuePair<GameObject, List<uint>>> inventory = new();

}
