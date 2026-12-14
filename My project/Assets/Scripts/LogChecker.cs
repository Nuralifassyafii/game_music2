using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class LogChecker : MonoBehaviour
{
    void Update()
    {
        Debug.Log("testMouse");
        if (Input.GetMouseButtonDown(0) && EventSystem.current != null)
        {
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            if (results.Count == 0)
            {
                Debug.Log("Klik tidak mengenai elemen UI apa pun.");
                return;
            }

            Debug.Log($"Paling depan kena klik: {results[0].gameObject.name}");
            for (int i = 0; i < results.Count; i++)
            {
                Debug.Log($"[{i}] {results[i].gameObject.name} (Module: {results[i].module.name})");
            }
        }
    }
}
