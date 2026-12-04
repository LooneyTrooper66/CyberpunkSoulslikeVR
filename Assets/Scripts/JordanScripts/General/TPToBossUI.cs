using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

// Jordan/Libby Script\\
public class TPToBossUI : MonoBehaviour
{
    [SerializeField] TMP_Text timerText;
    [SerializeField] float timer = 10;
    [SerializeField] Transform playerCam;

    [SerializeField] string uiText;
    [SerializeField] string nextScene;


    private void Update()
    {
        // make sure ui is always facing player
        if (playerCam != null) transform.LookAt(playerCam); 

        // display timer text and change scene
        timer -= Time.deltaTime;
        timerText.text = uiText + timer.ToString("0.00");

        if (timer <= 0)
        {
            GetAmmo.Instance.NewSceenLoad();
            SceneManager.LoadScene(nextScene);
        
        }
    }
}
