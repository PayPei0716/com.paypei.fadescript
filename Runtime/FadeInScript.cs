using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PayPei.FadeScript
{
    

    public class FadeInScript : MonoBehaviour
    {
        public Image fadePanel;
        public float fadeDuration;
        public GameObject Panel;

        // Start is called before the first frame update
        void Start()
        {
            StartCoroutine(FadeIn());
            
        }

        public IEnumerator FadeIn()
        {
            Panel.SetActive(true);
            fadePanel.enabled = true;
            float elapsedTime = 0f;
            Color startColor = fadePanel.color;
            Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0.0f);

            while(elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime/fadeDuration);
                fadePanel.color = Color.Lerp(startColor, endColor, t);
                yield return null;
            }

            fadePanel.color = endColor;
            
        }
    }
}

    // Update is called once per frame
    



