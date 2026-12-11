using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIQuizManager : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private Image fillImage;
    [SerializeField] private Slider slider;
    [SerializeField] private List<GameObject>
    private float countDownTime = 10f;
    
    public void ActivateCanvas()
    {
        canvas.SetActive(true);
    }

    public void DeactivateCanvas()
    {
        canvas.SetActive(false);
    }

    public void Change

    public void ChangeFillImageColor(float currentPercentage)
    {
        float percentage = currentPercentage / countDownTime * 100;
        if(percentage > 60f)
        {
            fillImage.color = Color.green;
        }
        else if(percentage <= 60f && percentage > 20f)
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
        float currentWaktu = waktu;

        while(currentWaktu > 0)
        {
            yield return new WaitForSeconds(1f);
            currentWaktu--;
            SetSliderValue(currentWaktu);
            ChangeFillImageColor(currentWaktu);
        }

        fillImage.color = Color.green;
        slider.value = 1;
    }

    [ContextMenu("startCount")]
    public void StartCountdown()
    {
        StartCoroutine(Countdown(countDownTime));
    }

}
