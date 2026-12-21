using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DestroyObject : MonoBehaviour
{
    public int points = 0;

    public Text score;



    void Update()
    {
        if(points > 0)
        {
            SceneManager.LoadScene("YouWin");
        }
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Bullet")
        {
            points++;
            score.text = "Score: " + points;
            Destroy(gameObject);
        }
    }
}
