using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DropProp : MonoBehaviour
{
    private bool isSmoking = false;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name);
        if(other.name != "girls")
        {
            if (isSmoking) return;
            isSmoking = true;
            Debug.Log(other.name);
            gameObject.transform.Find("BlueFumes").GetComponent<SmokeController>().PlaySmoke();
            DOVirtual.DelayedCall(5f, () => { isSmoking = false; });
        }
    }
}
