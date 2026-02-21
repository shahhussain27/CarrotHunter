using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Import the TextMeshPro namespace

public class Score : MonoBehaviour
{
    public static int scoreValue = 0;
    TMP_Text score;

    void Start()
    {
        score = GetComponent<TMP_Text>();


        if (score == null)
        {
            Debug.LogWarning("TMP_Text component not found on this GameObject. Make sure this script is attached to a GameObject with a TMP_Text component.");
        }
    }

    void Update()
    {

        if (score != null)
        {
            score.text = "Score: " + scoreValue + "/10";
        }
    }
}
