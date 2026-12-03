using UnityEngine;

public class GetAmmo : MonoBehaviour
{
    [SerializeField] AmmoBagObj currentAmmoBag;
    [SerializeField] AmmoBagObj savedAmmoBag;

    public static GetAmmo Instance;
    private void Start() {  Instance = this; }

    public WeaponClass WeaponClass;




    public void GrabAmmo()
    {
        //spawn weaponcla
        Instantiate(WeaponClass.magModel); 


        //link it to the hand that the player grabbed it with

        //other bits
    }

    public void OnSceneReLoad()
    {
        currentAmmoBag = savedAmmoBag;
    }
    public void NewSceenLoad()
    {
        savedAmmoBag = currentAmmoBag;
    }
}
