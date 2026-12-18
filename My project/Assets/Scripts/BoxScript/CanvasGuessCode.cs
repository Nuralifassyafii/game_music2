using System.Collections;
using UnityEngine;

public class CanvasGuessCode : MonoBehaviour
{

    [SerializeField] private GameObject conclusionCanvas;
    private string boxAnswer = "";
    private GameObject boxGO;
    private int interactPlayerNumber;
    private int boxCount = 10;
    private FinalResult result;
    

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
            CheckBoxes();
            Cursor.visible = false;
        }
        else
        {
            //add notif salah disini   
        }
    }

    public void CheckBoxes()
    {
        if(boxCount > 1)
        {
            boxCount--;
        }
        else
        {
            //show conclusion panel here
            conclusionCanvas.SetActive(true);
            BoxMovementPlayer[] boxPlayers = FindObjectsByType<BoxMovementPlayer>(FindObjectsSortMode.None);
            int scoreMerah = 0;
            int scoreBiru = 0;
            for(int i = 0; i < boxPlayers.Length; i++)
            {
                if (boxPlayers[i].GetPlayerNumber() == 0)
                {
                    scoreMerah = boxPlayers[i].GetPlayerScore();
                }

                if (boxPlayers[i].GetPlayerNumber() == 1)
                {
                    scoreBiru = boxPlayers[i].GetPlayerScore();
                }
            }
            result.ShowScore(scoreMerah,scoreBiru);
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
        result = FindFirstObjectByType<FinalResult>();
    }

    private void Awake()
    {
        conclusionCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
