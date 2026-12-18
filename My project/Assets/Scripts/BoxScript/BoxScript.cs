using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class BoxScript : MonoBehaviour
{
    [SerializeField] private string boxAnswer;
    [SerializeField] private int boxId;
    [SerializeField] private CanvasGuessCode canvasGuessGO;

    private bool isCooldown = false;
    private SetAnimationNotif notification;
    private WorldSystemManager worldSystemManager;
    private Material material;
    private string inputAnswer;

    void Start()
    {
        notification = FindFirstObjectByType<SetAnimationNotif>();
        worldSystemManager = FindFirstObjectByType<WorldSystemManager>();
        Cursor.visible = false;
        material = GetComponent<Renderer>().material;
    }

    private void Awake()
    {
        //add deactivate canvas here if needed
    }

    public int GetIdBox()
    {
        return boxId;
    }


    // Update is called once per frame
    void Update()
    {

    }

    public void SetIsCooldown(Boolean Cooldown)
    {
        isCooldown = Cooldown;
    }

    public void ShowCanvasQuiz(int playerNumber)
    {
        if (canvasGuessGO == null) return;

        Cursor.visible =true;
        canvasGuessGO.ActivateGameObject(gameObject,boxAnswer,playerNumber);
    }

    public void CompareAnswer(string input)
    {

    }

    public void ShowNotification()
    {
        notification.TriggerAnimation();
    }

    public IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(5f);
        isCooldown = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        material.color = Color.lightBlue;
    }

    private void OnCollisionExit(Collision collision)
    {
        material.color = Color.white;
    }
}
