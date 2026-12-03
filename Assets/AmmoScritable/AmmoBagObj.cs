using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "AmmoBagObj", menuName = "Scriptable Objects/AmmoBagObj")]
public class AmmoBagObj : ScriptableObject
{
    public Dictionary<Magazine, float> Ammo;



}
