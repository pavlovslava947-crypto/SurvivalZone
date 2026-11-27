using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ImageFader : MonoBehaviour
{
    [SerializeField] private Image _fadeImage;
    public IEnumerator FadeToBlack(Image fadeImage)
    {
        for (float i = 0; i <= 1; i += Time.deltaTime)
        {
            fadeImage.color = new Color(0, 0, 0, i);
            yield return null;
        }
    }
    public IEnumerator FadeToBlack()
    {
        for (float i = 0; i <= 1; i += Time.deltaTime)
        {
            _fadeImage.color = new Color(0, 0, 0, i);
            yield return null;
        }
    }
}
