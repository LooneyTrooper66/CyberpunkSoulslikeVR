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
    List<KeyValuePair<GameObject, List<uint>>> _inventory = new() { };

    public List<KeyValuePair<GameObject, List<uint>>> inventory
    { get { return _inventory;}set { _inventory = value; Length = _inventory.Count; } }
    //store the prefab type then the magasine informationnn such as ammo and just the ammo

    public int Length;

}
