using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TebakLaguUIQuizManager : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private Image fillImage;
    [SerializeField] private Slider slider;
    [SerializeField] private List<ClassChoicesUI> texts;
    [SerializeField] private GameObject conclusionCanvas;

    [Header("Manual Overide Variable")]
    [SerializeField] private GameObject result;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text ChoosenTeamText;
    [SerializeField] private AudioSource pickedAudioSource;

    private WorldSystemManager worldSystemManager;
    private String PickedTeam;
    private int idSelectedMusicBox;
    private MovementPlayerTebakLagu player;
    private AudioClip pickedMusicStart;
    private AudioClip pickedMusicEnd;
    private String ChoosenPlayer;
    private Boolean isLocked = false;
    private float countDownTime = 60f;
    private GameObject musicBoxObject;
    private int countBoxes = 10;
    private FinalResult finalResult;

    private void Awake()
    {
        conclusionCanvas.SetActive(false);
    }

    void Start()
    {
        finalResult = FindFirstObjectByType<FinalResult>();
        worldSystemManager = FindFirstObjectByType<WorldSystemManager>();
    }

    public void ActivateCanvas()
    {
        canvas.SetActive(true);
    }

    public void DeactivateCanvas()
    {
        canvas.SetActive(false);
    }

    public void SetPickedMusicStart(AudioClip audioClip)
    {
        pickedMusicStart = audioClip;
    }

    public void SetPickedMusicEnd(AudioClip audioClip)
    {
        pickedMusicEnd = audioClip;
    }

    public void SetPickedTeam(int id)
    {
        if (id == 1)
        {
            PickedTeam = "Merah";
        }
        else
        {
            PickedTeam = "Biru";
        }
    }

    public void SetIdSelectedMusicBox(int id)
    {
        idSelectedMusicBox = id;
    }

    public int GetIdSelectedMusicBox()
    {
        return idSelectedMusicBox;
    }

    public Boolean GetIsLocked()
    {
        return isLocked;
    }

    public void SetChoosenPlayer(String player)
    {
        ChoosenPlayer = player;
    }

    public String GetChoosenPlayer()
    {
        return ChoosenPlayer;
    }

    public void SetIsLocked(Boolean locked)
    {
        isLocked = locked;
    }

    public void SetPlayer(MovementPlayerTebakLagu player)
    {
        this.player = player;
    }

    public void PlayMusic(AudioClip music)
    {
        pickedAudioSource.PlayOneShot(music, 1f);
    }

    public void StopMusicStart()
    {
        pickedAudioSource.Stop();
    }

    public void SetMusicBoxObject(GameObject boxObject)
    {
        musicBoxObject = boxObject;
    }

    public void SetChoosenPlayerText(int id)
    {
        SetPickedTeam(id);
        ChoosenTeamText.text = "Silahkan jawab tim " + PickedTeam;
    }

    public void ChangeChoices(List<String> texes)
    {
        if (texes.Capacity == texts.Capacity)
        {
            for (int i = 0; i < texts.Capacity; i++)
            {
                texts[i].choicesText.text = texes[i];
            }
        }
        else
        {
            Debug.Log("salah system dari change choices");
        }
    }

    public void FilledCorrectAnswer(int number)
    {
        texts[number].isTrue = true;
    }

    public void AnswerQuestion(int number)
    {
        StopAllCoroutines();
        if (texts[number].isTrue)
        {
            //right system here
            RightAnswer();
        }
        else
        {
            //box cooldown system here
            WrongAnswer();
        }
        EmptyIsTrue();
    }

    public void EmptyIsTrue()
    {
        foreach (ClassChoicesUI choices in texts)
        {
            choices.isTrue = false;
        }
    }

    public void WrongAnswer()
    {
        ChangeResultText("Sayang sekali tim " + PickedTeam + " belum benar \n cooldown 5 detik");
        ShowResultObject();
        StartCoroutine(ShowResult(false));
        worldSystemManager.SetIsMoving(true);
        WrongChoices(idSelectedMusicBox);
        player = null;
    }

    public void RightAnswer()
    {
        StopMusicStart();
        ChangeResultText("Selamat tim " + PickedTeam + " benar \n +10 point");
        ShowResultObject();
        StartCoroutine(ShowResult(true));
        player.AddScore(10);
        worldSystemManager.SetIsMoving(true);
        player = null;
        Destroy(musicBoxObject);

        //checking boxes
        if (countBoxes > 1)
        {
            countBoxes--;
        }
        else
        {
            StopMusicStart();
            MovementPlayerTebakLagu[] players = FindObjectsByType<MovementPlayerTebakLagu>(FindObjectsSortMode.None);
            int scoreMerah = 0;
            int scoreBiru = 0;
            for (int i = 0; i < players.Length; i++)
            {
                if (players[i].GetPlayerNumber() == 1)
                {
                    scoreMerah = players[i].GetPlayerScore();
                }

                if (players[i].GetPlayerNumber() == 2)
                {
                    scoreBiru = players[i].GetPlayerScore();
                }
            }
            conclusionCanvas.SetActive(true);
            finalResult.ShowScore(scoreMerah, scoreBiru);
        }
    }

    public void WrongChoices(int idMusicBox)
    {
        MusicBoxTebakLagu musicBox = musicBoxObject.GetComponent<MusicBoxTebakLagu>();
        if (idSelectedMusicBox == idMusicBox)
        {
            musicBox.SetIsCooldown(true);
            musicBox.StartCoroutine(musicBox.Cooldown());
        }
        SetIsLocked(false);
        Cursor.visible = false;
    }

    public void ShowResultObject()
    {
        canvas.SetActive(false);
        result.SetActive(true);
    }

    public void StopMusicAndHideResult()
    {
        StopMusicStart();
        result.SetActive(false);
        SetIsLocked(false);
        Cursor.visible = false;
    }

    private IEnumerator ShowResult(Boolean isCorrect)
    {
        if (isCorrect)
        {
            PlayMusic(pickedMusicEnd);
            yield return new WaitForSeconds(60f);
            StopMusicAndHideResult();
        }
        else
        {
            yield return new WaitForSeconds(1f);
            StopMusicAndHideResult();
        }
    }

    public void ChangeResultText(String text)
    {
        resultText.text = text;
    }

    public void ChangeFillImageColor(float currentPercentage)
    {
        float percentage = currentPercentage / countDownTime * 100;
        if (percentage > 60f)
        {
            fillImage.color = Color.green;
        }
        else if (percentage <= 60f && percentage > 20f)
        {
            fillImage.color = Color.yellow;
        }
        else
        {
            fillImage.color = Color.red;
        }
    }

    public void SetSliderValue(float currentTime)
    {
        float percentage = currentTime / countDownTime;
        slider.value = percentage;
    }
    IEnumerator Countdown(float waktu)
    {
        fillImage.color = Color.green;
        slider.value = 1;
        float currentWaktu = waktu;

        while (currentWaktu > 0)
        {
            yield return new WaitForSeconds(1f);
            currentWaktu--;
            SetSliderValue(currentWaktu);
            ChangeFillImageColor(currentWaktu);
        }
        WrongAnswer();
    }

    public void StartCountdown()
    {
        StartCoroutine(Countdown(countDownTime));
    }
}
