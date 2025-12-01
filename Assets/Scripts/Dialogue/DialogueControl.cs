using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueControl : MonoBehaviour
{
    [System.Serializable]
    public enum idiom
    {
        pt,
        eng,
        spa
    }

    public idiom idiomList;

    [Header("Components")]
    public GameObject dialogueWindow;
    public Image profileSprite;
    public Text speechText;
    public Text actorNameText;

    [Header("Settings")]
    public float typingSpeed;

    //control variables
    private bool _isShowing;
    public bool isShowing
    {
        get { return _isShowing; }
        set { _isShowing = value; }
    }

    private int _index;
    public int index
    {
        get { return _index; }
        set { _index = value; }
    }

    private String[] _sentences;
    public String[] sentences
    {
        get { return _sentences; }
        set { _sentences = value; }
    }

    private String[] _actorNames;
    public String[] actorNames
    {
        get { return _actorNames; }
        set { _actorNames = value; }
    }

    private Sprite[] _profileSprites;
    public Sprite[] profileSprites
    {
        get { return _profileSprites; }
        set { _profileSprites = value; }
    }
    public static DialogueControl instance;

    private void Awake ()
    {
        instance = this;
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    IEnumerator TypeSentence()
    {
        foreach(char letter in sentences[index].ToCharArray())
        {
            if(isShowing == false)
            {
                break;
            }
            speechText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    public void NextSentence()
    {
        if(speechText.text == sentences[index])
        {
            if(index < sentences.Length-1)
            {
                index ++;
                profileSprite.sprite = profileSprites[index];
                actorNameText.text = actorNames[index];
                speechText.text = "";
                StartCoroutine(TypeSentence());
            }
            else
            {
                speechText.text = "";
                actorNameText.text = "";
                index = 0;
                dialogueWindow.SetActive(false);
                sentences = null;
            }
        }
    }

    public void Speech(String[] text, String[] names, Sprite[] sprites)
    {
        if(!isShowing)
        {
            dialogueWindow.SetActive(true);
            sentences = text;
            actorNames = names;
            profileSprites = sprites;
            profileSprite.sprite = profileSprites[index];
            actorNameText.text = actorNames[index];
            isShowing = true;
            StartCoroutine(TypeSentence());
        }
    }
}
