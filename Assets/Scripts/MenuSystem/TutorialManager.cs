using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public GameObject kbmInfoPanel; 
    public GameObject padInfoPanel;

    public GameObject oldInfoText;
    public GameObject oldKbmText; 
    public GameObject oldPadText;

    public void EnableKbm() // deactivates oldInfoText; 
    { oldKbmText.SetActive(false); // noMoreKbmText; 
        oldPadText.SetActive(false); // noMorePadText; 
        oldInfoText.SetActive(false); // noMoreInfoText; 
        
        kbmInfoPanel.SetActive(true); } // yesToNewKbmText; 

    public void EnablePad() // deactivates oldInfoText; 
    { oldKbmText.SetActive(false); // noMoreKbmText; 
        oldPadText.SetActive(false); // noMorePadText; 
        oldInfoText.SetActive(false); // noMoreInfoText; 
        
        padInfoPanel.SetActive(true); } // yesToNewPadText; 
}
