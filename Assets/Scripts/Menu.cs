using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

public class Menu : MonoBehaviour
{
    //MainMenu script
    [Header("<color=red>Menu Open </color>")]
    InputAction openMenu;
    public InputActionAsset lefthandInputsystem;
    public InputActionReference actionRef;
    bool MenuState;
    public Transform leftHand;
    public float distance;
    public LayerMask mask;

    public GameObject MenuObject;
    Vector3 spawnPos;
    public XRBaseInteractor rightHand;

    public GameObject respawnUI;

    [Header("<color=blue>Menus  </color>")]
    [SerializeField] GameObject primaryMenu;
    [SerializeField] GameObject SecondaryMenu;


    [Header("AutoEquip")]
    public GameObject lefthandobj;
    public IXRSelectInteractor lefthand;
    public XRInteractionManager manager;

    private void Awake()
    {

        lefthand = lefthandobj.GetComponent<IXRSelectInteractor>();
        //openMenu = InputSystem.actions.FindAction("ToggleMenu");
        //openMenu = lefthandInputsystem.FindActionMap("XRI Left Interaction").FindAction("ToggleMenu");
        //openMenu.performed += cxt => ToggleMenu();
        actionRef.action.RemoveAllBindingOverrides();
        actionRef.action.Enable();
        actionRef.action.performed += ToggleMenu;
    }
    public void OnDestroy()
    {
        actionRef.action.performed -= ToggleMenu;
    }

    //script called when the menu is open
    public void ToggleMenu(InputAction.CallbackContext context)
    {
        //Debug.Log("Menu!");
        if (MenuState == true) { CloseMenu(); return; }
        MenuState = true;
        //RaycastHit hit;
        //Physics.Raycast(leftHand.position, leftHand.forward, out hit ,distance, mask, QueryTriggerInteraction.Ignore);

        //Debug.Log(leftHand.position);
        //Debug.Log(leftHand.forward);

        //Debug.DrawRay(leftHand.position, leftHand.forward * distance, Color.aliceBlue,10);

        //Debug.Log(hit.point);


        spawnPos = leftHand.position + (leftHand.transform.forward * distance);
        MenuObject.transform.position = spawnPos;
        /* if(hit.point == null)
         {
             //spawn it a fixed distance forward
             MenuObject.transform.position = leftHand.position + (leftHand.transform.forward * distance);
         }
         else
         {
             MenuObject.transform.position = Vector3.Lerp(leftHand.transform.position, hit.point, 0.75f);
         }*/
        MenuObject.transform.LookAt(leftHand.transform.position);

        MenuObject.SetActive(true);
    }
    public void CloseMenu()
    {
        MenuState = false;
        MenuObject.SetActive(false);
        SecondaryMenu.SetActive(false);
        primaryMenu.SetActive(true);
    }


    public void GrabWeapon(GameObject Prefab)
    {
        //no idea how to spawn a weapon in the players hands
        GameObject Spawned = Instantiate(Prefab);
        Spawned.transform.position = lefthand.transform.position;
        manager.SelectEnter(lefthand, Spawned.GetComponent<XRGrabInteractable>());

        //Spawned.transform.position = spawnPos;
        CloseMenu();

        //Spawned.transform.position = this.transform.position;
       //rightHand.GetComponent<XRBaseInteractor>().IsSelecting(Spawned.GetComponent<XRGrabInteractable>());
        //grab a weapon from the menu/enable a weapon
    }

    public void OpenSecondaryMenu()
    {
        primaryMenu.SetActive(false);
        SecondaryMenu.SetActive(true);
    }

    public void ExitGsme()
    {
        Application.Quit();
    }

    public void LoadScene(string SceneName)
    {
        //save the ammo
        GetAmmo.Instance.NewSceenLoad();


        SceneManager.LoadScene(SceneName);
    }
    public void Respawn()
    {
        respawnUI.SetActive(true);
    }

}
