using System.Collections;
using UnityEngine;

public class CanvasGuessCode : MonoBehaviour
{
    private string boxAnswer = "";
    private GameObject boxGO;
    private int interactPlayerNumber;

    public void ActivateGameObject(GameObject boxObject, string answer, int playerNumber)
    {
        SetBoxAnswer(answer);
        SetBoxGO(boxObject);
        SetInteractPlayerNumber(playerNumber);
        gameObject.SetActive(true);
        StartCoroutine(CountdownCanvas());
    }

    public void SetInteractPlayerNumber(int playerNumber)
    {
        interactPlayerNumber = playerNumber;
    }

    public void SetBoxAnswer(string answer)
    {
        boxAnswer = answer;
    }

    public void SetBoxGO(GameObject boxObject)
    {
        boxGO = boxObject;
    }

    private IEnumerator CountdownCanvas()
    {
        yield return new WaitForSeconds(10f);
        gameObject.SetActive(false);
    }

    public void CheckAnswer(string answer)
    {
        StopAllCoroutines();
        gameObject.SetActive(false);
        if (boxAnswer == answer)
        {
            Destroy(boxGO);
            AddScoreToPlayer();
            Cursor.visible = false;
        }
        else
        {
            //add notif salah disini   
        }
    }

    public void AddScoreToPlayer()
    {
        BoxMovementPlayer[] interactPlayer = FindObjectsByType<BoxMovementPlayer>(FindObjectsSortMode.None);
        foreach(BoxMovementPlayer player in interactPlayer)
        {
            if(player.GetPlayerNumber() == interactPlayerNumber)
            {
                player.AddScore(10);
            }
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
