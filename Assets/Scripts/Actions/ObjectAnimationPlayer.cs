using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectAnimationPlayer : MonoBehaviour
{
    [SerializeField] private ParticleSystem _onFocus;
    [SerializeField] private ParticleSystem _onRight;
    [SerializeField] private ParticleSystem _onWrong;
    [SerializeField] private Animator _objectAnimator;

    private const string ANIMATOR_FOCUS_PARAM = "OnFocus";
    private const string ANIMATOR_RIGHT_PARAM = "IsRight";

    public void PlayFocus(bool isFocus)
    {
        //_objectAnimator.SetBool(ANIMATOR_FOCUS_PARAM, isFocus);
        AudioPlayer.Instance.PlayAudioOnFocus(isFocus);
        if (isFocus)
        {
            _onFocus.Play();
        }
        else
        {
            _onFocus.Stop();
        }
    }

    public void PlayRightAnswer(bool isRightAnswer)
    {
        PlayFocus(false);
        //_objectAnimator.SetBool(ANIMATOR_RIGHT_PARAM, isRightAnswer);
        AudioPlayer.Instance.PlayAudioRight(isRightAnswer);
        if (isRightAnswer)
        {
            _onRight.Play();
        }
        else
        {
            _onWrong.Play();
        }
    }
}
