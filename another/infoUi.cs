using UnityEngine;

public class infoUi : MonoBehaviour
{
    public GameObject info;
    public bool isOpen = false;
    public void OpenClose()
    {
        if (isOpen)
        {
            info.SetActive(false);
            isOpen = false;
        }
        else
        {
            info.SetActive(true);
            isOpen = true;
        }
    }
    public void ClosePlusTime()
    {
        if (isOpen)
        {
            info.SetActive(false);
            isOpen = false;
            Time.timeScale = 1;
        }
        else
        {
            info.SetActive(true);
            isOpen = true;
            Time.timeScale = 0;

        }
    }
}
