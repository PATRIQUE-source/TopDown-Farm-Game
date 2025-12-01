using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEditor;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "New Dialogue/Dialogue")]
public class DialogueSetttings : ScriptableObject
{
    [Header("Settings")]
    public GameObject actor;

    [Header("Dialogue")]
    public Sprite speakerSprite;
    public String sentence;

    public List<Sentences> dialogues = new List<Sentences>();
}

[System.Serializable]
public class Sentences
{
    public string actorName;
    public Sprite profile;
    public Languages language;
}

[System.Serializable]
public class Languages
{
    public string portuguese;
    public string english;
    public string spanish;
}

#if UNITY_EDITOR
[CustomEditor(typeof(DialogueSetttings))]
public class BuilderEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DialogueSetttings dialogueSetttings = (DialogueSetttings)target;

        Languages languages = new Languages();
        languages.portuguese = dialogueSetttings.sentence;

        Sentences sentences = new Sentences();
        sentences.profile = dialogueSetttings.speakerSprite;
        sentences.language = languages;

        if(GUILayout.Button("Create Dialogue"))
        {
            if(dialogueSetttings.sentence != "")
            {
                dialogueSetttings.dialogues.Add(sentences);

                dialogueSetttings.speakerSprite = null;
                dialogueSetttings.sentence = "";
            }
        }
    }
}

#endif