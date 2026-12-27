using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PayPei.FadeScript
{
    public class FadeOutSceneLoader : MonoBehaviour
    {
        public Image fadePanel;
        public float fadeDuration;

        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            
        }

        public void OnClick()
        {
            StartCoroutine(FadeOutAndLoadScene());
        }

        public IEnumerator FadeOutAndLoadScene()
        {
            fadePanel.enabled = true;
            float elapsedTime = 0.0f;
            Color startColor = fadePanel.color;
            Color endColor = new Color(startColor.r, startColor.g, startColor.b, 1.0f);

            while(elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime/fadeDuration);
                fadePanel.color = Color.Lerp(startColor, endColor, t);
                yield return null;
            }

            fadePanel.color = endColor;
            SceneManager.LoadScene("GameScene");
        }
    }
}
