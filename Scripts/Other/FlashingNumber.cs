using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class FlashingNumber : MonoBehaviour
{
    public Text numText;

    private float speed = 1.5f, offset = 1;



    private void OnEnable() => StartCoroutine(Flashing());

    public IEnumerator Flashing()
    {
        float tartgetPos = transform.position.y + offset;

        while(transform.position.y < tartgetPos)
        {
            yield return null;
            transform.Translate(Vector2.up * speed * Time.deltaTime);
        }

        GameBootstrap.ReturnNumObject(this);
    }

}
