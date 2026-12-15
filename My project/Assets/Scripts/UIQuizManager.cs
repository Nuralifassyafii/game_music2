using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIQuizManager : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private Image fillImage;
    [SerializeField] private Slider slider;
    [SerializeField] private List<ClassChoicesUI> texts;

    [Header("Manual Overide Variable")]
    [SerializeField] private GameObject result;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private AudioSource pickedAudioSource;

    private WorldSystemManager worldSystemManager;
    private MovementPlayer player;
    private AudioClip pickedMusic;
    private Boolean isLocked = false;
    private float countDownTime = 10f;
    private GameObject musicBoxObject;

    void Start()
    {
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

    public void SetPickedMusic(AudioClip audioClip)
    {
        pickedMusic = audioClip;
    }

    public Boolean GetIsLocked()
    {
        return isLocked;
    }

    public void SetIsLocked(Boolean locked)
    {
        isLocked = locked;
    }

    public void SetPlayer(MovementPlayer player)
    {
        this.player = player;
    }

    public void PlayMusic()
    {
        pickedAudioSource.PlayOneShot(pickedMusic, 1f);
    }

    public void StopMusic()
    {
        pickedAudioSource.Stop();
    }

    public void SetMusicBoxObject(GameObject boxObject)
    {
        musicBoxObject = boxObject;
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
            ChangeResultText("Selamat tim XXX benar \n +10 point");
            ShowResultObject();
            StartCoroutine(ShowResult());
            player.AddScore(10);
            worldSystemManager.SetIsMoving(true);
            player = null;
            Destroy(musicBoxObject);
        }
        else
        {
            //box cooldown system here
            ChangeResultText("Sayang sekali tim xxx belum benar \n cooldown 5 detik");
            ShowResultObject();
            StartCoroutine(ShowResult());
            WrongChoices();
            worldSystemManager.SetIsMoving(true);
            player = null;
        }
        SetIsLocked(false);
        Cursor.visible = false;
    }

    public void WrongChoices()
    {
        MusicBoxScripts musicBox = musicBoxObject.GetComponent<MusicBoxScripts>();
        musicBox.SetIsCooldown(true);

        musicBox.StartCoroutine(musicBox.Cooldown());
    }

    public void ShowResultObject()
    {
        canvas.SetActive(false);
        result.SetActive(true);
    }

    private IEnumerator ShowResult()
    {
        yield return new WaitForSeconds(1f);
        StopMusic();
        result.SetActive(false);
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

    }

    public void StartCountdown()
    {
        StartCoroutine(Countdown(countDownTime));
    }

}
