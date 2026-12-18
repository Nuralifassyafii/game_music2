using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FinalResult : MonoBehaviour
{
    [SerializeField] private StructUIPlayer TimMerah;
    [SerializeField] private StructUIPlayer TimBiru;
    [SerializeField] private TMP_Text textScoreTimMerah;
    [SerializeField] private TMP_Text textScoreTimBiru;
    [SerializeField] private TMP_Text textCongrats;
    [SerializeField] private Animator congratsAnimation;
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private GameObject sliderTimMerah;
    [SerializeField] private GameObject sliderTimBiru;
    [SerializeField] private GameObject scoreTimMerah;
    [SerializeField] private GameObject scoreTimBiru;
    [SerializeField] private GameObject congrats;

    private float maxScore = 220f;


    void Start()
    {
        sliderTimMerah.SetActive(false);
        sliderTimBiru.SetActive(false);
        scoreTimMerah.SetActive(false);
        scoreTimBiru.SetActive(false);
        congrats.SetActive(false);
    }

    private IEnumerator fillSlider(float scoreValue, bool isTimMerah)
    {
        //show slider
        float valueSlider = 0;
        if (isTimMerah)
        {
            textScoreTimMerah.text = "Score : " + scoreValue;
            sliderTimMerah.SetActive(true);
            while (valueSlider < scoreValue)
            {
                valueSlider += 10f;
                TimMerah.sliderPlayer.value = valueSlider / maxScore;
                yield return new WaitForSeconds(.5f);
            }
        }
        else
        {
            textScoreTimBiru.text = "Score : " + scoreValue;
            sliderTimBiru.SetActive(true);
            while (valueSlider < scoreValue)
            {
                valueSlider += 10f;
                TimBiru.sliderPlayer.value = valueSlider / maxScore;
                yield return new WaitForSeconds(.5f);
            }
        }

        yield return new WaitForSeconds(1f);

        ShowScore(isTimMerah);
    }

    public void ShowScore(int scoreTimMerah, int scoreTimBiru)
    {
        StartCoroutine(DelayShowScore(scoreTimMerah,scoreTimBiru));
    }

    private IEnumerator DelayShowScore(int scoreTimMerah,int scoreTimBiru)
    {
        StartCoroutine(fillSlider(scoreTimMerah, true));

        yield return new WaitForSeconds(10f);

        StartCoroutine(fillSlider(scoreTimBiru, false));

        yield return new WaitForSeconds(7f);

        StartShowCongrats(CheckWhoWin(scoreTimMerah,scoreTimBiru));
    }

    public Boolean CheckWhoWin(int scoreTimMerah,int scoreTimBiru)
    {
        return scoreTimMerah > scoreTimBiru;
    }

    public void ShowScore(bool isMerahMenang)
    {
        if (isMerahMenang)
        {
            scoreTimMerah.SetActive(true);
        }
        else
        {
            scoreTimBiru.SetActive(true);
        }
    }

    public void StartFillSlider(float scoreValue)
    {
        //open slider
        //fill slider
        //open score
    }

    public void SetCongratsText(string text)
    {
        textCongrats.text = text;
    }

    public void StartShowCongrats(bool isTimMerah)
    {
        if (isTimMerah)
        {
            SetCongratsText("Selamat kepada tim : \n" + TimMerah.playerName);
        }
        else
        {
            SetCongratsText("Selamat kepada tim : \n" + TimBiru.playerName);
        }
        StartCoroutine(ShowCongrats());
    }

    private IEnumerator ShowCongrats()
    {
        yield return new WaitForSeconds(2f);
        congrats.SetActive(true);
        audioSource.PlayOneShot(audioClip, 1f);
    }


    // Update is called once per frame
    void Update()
    {

    }
}
