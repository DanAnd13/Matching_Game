using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource _audioPlayer;
    [SerializeField] private AudioClip _focusAudio;
    [SerializeField] private AudioClip _rightAudio;
    [SerializeField] private AudioClip _wrongAudio;

    public static AudioPlayer Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayAudioOnFocus(bool startPlay)
    {
        _audioPlayer.loop = startPlay;
        if (startPlay)
        {
            StopPlaying();
            _audioPlayer.clip = _focusAudio;
            _audioPlayer.Play();
        }
        else
        {
            StopPlaying();
        }
    }

    public void PlayAudioRight(bool startPlay)
    {
        _audioPlayer.loop = false;
        if (startPlay)
        {
            StopPlaying();
            _audioPlayer.clip = _rightAudio;
            _audioPlayer.Play();
        }
        else
        {
            StopPlaying();
            _audioPlayer.clip = _wrongAudio;
            _audioPlayer.Play();
        }
    }

    private void StopPlaying()
    {
        _audioPlayer.Stop();
        _audioPlayer.clip = null;
    }
}
