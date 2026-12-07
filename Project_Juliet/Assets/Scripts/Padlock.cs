using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Padlock : MonoBehaviour
{
    private int correctCode = 0828;
    int enteredCode;
    public TextMeshProUGUI firstTxt;
    public TextMeshProUGUI secondTxt;
    public TextMeshProUGUI thirdTxt;
    public TextMeshProUGUI fourthTxt;
    public Image img;
    public Sprite newImg;
    public Animator anim;
    private bool solved = false;
    private void Start()
    {

    }
    public void Update()
    {
        Spells.inPauseMenu = true;
        CheckCode();
    }
    public void CheckCode()
    {
        if (solved) return;

        string codeString = firstTxt.text + secondTxt.text + thirdTxt.text + fourthTxt.text;
        enteredCode = int.Parse(codeString);

        if (enteredCode == correctCode)
        {
            solved = true;
            Debug.Log("Correct code entered!");
            img.sprite = newImg;
            Invoke(nameof(Leave), 0.5f);
            Invoke(nameof(WallUnlocked), 0.8f);
        }
        else
        {
        }
    }
    public void WallUnlocked()
    {
        anim.SetTrigger("WallDown");
    }
    public void Leave()
    {
        Close();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        Spells.inPauseMenu = false;
    }
}

