using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicBoxTebakLagu : MonoBehaviour
{
    [SerializeField] private AudioClip musicClipStart;
    [SerializeField] private AudioClip musicClipEnd;
    [SerializeField] private List<String> choices;
    [SerializeField] private int correctAnswer; // 1-4
    [SerializeField] private int idMusicBox;

    private Boolean isCooldown = false;
    private SetAnimationNotif notification;
    private WorldSystemManager worldSystemManager;
    private TebakLaguUIQuizManager uiQuizManager;
    private Material material;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        notification = FindFirstObjectByType<SetAnimationNotif>();
        worldSystemManager = FindFirstObjectByType<WorldSystemManager>();
        Cursor.visible = false;
        material = GetComponent<Renderer>().material;
    }

    private void Awake()
    {
        uiQuizManager = FindFirstObjectByType<TebakLaguUIQuizManager>();
        uiQuizManager.DeactivateCanvas();
    }


    // Update is called once per frame
    void Update()
    {

    }

    public void SetIsCooldown(Boolean Cooldown)
    {
        isCooldown = Cooldown;
    }

    public int GetIdMusicBox()
    {
        return idMusicBox;
    }

    public void ShowCanvasQuiz()
    {
        if (uiQuizManager != null)
        {
            uiQuizManager.ActivateCanvas();
        }
        uiQuizManager.ChangeChoices(choices);
        uiQuizManager.FilledCorrectAnswer(correctAnswer);
        uiQuizManager.SetIdSelectedMusicBox(idMusicBox);
    }

    public void Playing(MovementPlayerTebakLagu player, int playerId, int idMusicBox)
    {
        if (!isCooldown && !uiQuizManager.GetIsLocked())
        {
            uiQuizManager.SetIsLocked(true);
            worldSystemManager.SetIsMoving(false);
            uiQuizManager.SetPlayer(player);
            uiQuizManager.SetChoosenPlayerText(playerId);
            Cursor.visible = true;
            ShowCanvasQuiz();
            uiQuizManager.SetPickedMusicStart(musicClipStart);
            uiQuizManager.SetPickedMusicEnd(musicClipEnd);
            uiQuizManager.SetMusicBoxObject(gameObject);
            uiQuizManager.PlayMusic(musicClipStart);
            uiQuizManager.StartCountdown();
        }
        else
        {
            //set alert here
            Debug.Log("Still Cooldown");
            ShowNotification();
        }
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
        material.color = Color.yellow;
    }

    private void OnCollisionExit(Collision collision)
    {
        material.color = Color.white;
    }
}
