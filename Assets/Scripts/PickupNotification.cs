using System.Collections;
using UnityEngine;
using TMPro;

public class PickupNotification : MonoBehaviour
{
    TMP_Text notificationText;
    Coroutine hideCoroutine;

    void Start()
    {
        GameObject obj = GameObject.Find("ShipPartNotification");
        if (obj != null) notificationText = obj.GetComponent<TMP_Text>();
        if (notificationText != null) notificationText.enabled = false;
    }

    public void ShowShipPart(int parts)
    {
        if (notificationText == null) return;

        notificationText.text = "+1 Spaceship Part\n" + parts + " / 6";
        notificationText.enabled = true;

        if (hideCoroutine != null) StopCoroutine(hideCoroutine);
        hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        notificationText.enabled = false;
        hideCoroutine = null;
    }
}
