using System.IO.Compression;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class NPCDialogue : MonoBehaviour
{
    public float dialogueRange;
    public LayerMask playerLayer;

    public DialogueSetttings dialogue;

    bool isInArea;

    private List<String> sentences = new List<String>();
    private List<String> names = new List<String>();
    private List<Sprite> sprites = new List<Sprite>();

    void Start()
    {
        GetNPCInfo();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E) && isInArea)
        {
            DialogueControl.instance.Speech(sentences.ToArray(), names.ToArray(), sprites.ToArray());
        }
    }

    void GetNPCInfo ()
    {
        for(int i = 0; i < dialogue.dialogues.Count; i++)
        {
            switch(DialogueControl.instance.idiomList)
            {
                case DialogueControl.idiom.pt:
                    sentences.Add(dialogue.dialogues[i].language.portuguese);
                    break;
                
                case DialogueControl.idiom.eng:
                    sentences.Add(dialogue.dialogues[i].language.english);
                    break;

                case DialogueControl.idiom.spa:
                    sentences.Add(dialogue.dialogues[i].language.spanish);
                    break;
            }

            names.Add(dialogue.dialogues[i].actorName);
            sprites.Add(dialogue.dialogues[i].profile);
        }
    }

    void FixedUpdate()
    {
        ShowDialogue();
    }

    void ShowDialogue()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, dialogueRange, playerLayer);

        if(hit != null)
        {
            isInArea = true;
            //Debug.Log("Player na area de colisao");
        }
        else
        {
            isInArea = false;
            //Debug.Log("Nenhum player detectado");
            DialogueControl.instance.dialogueWindow.SetActive(false);
            DialogueControl.instance.isShowing = false;
            DialogueControl.instance.speechText.text = "";
            DialogueControl.instance.index = 0;
            DialogueControl.instance.sentences = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, dialogueRange);
    }
}
