using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ProcedureFadeCanvas : FadeCanvas
{
    [SerializeField] private AudioClip sfxToPlay;
    public UnityEvent onProceedureComplete;

    public override void Awake()
    {
        // do nothing, just stop the fade in
    }

    public void StartProcedureFade()
    {
        StartCoroutine(ProcedureFade());
    }

    private IEnumerator ProcedureFade()
    {
        animator.Play("Procedure Fade");
        yield return new WaitForSeconds(1);

        GetComponent<AudioSource>().clip = sfxToPlay;
        GetComponent<AudioSource>().Play();

        yield return new WaitForSeconds(1);
        onProceedureComplete.Invoke();

        yield return null;
    }
}
