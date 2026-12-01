using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class IntroWakeUpMission : MonoBehaviour
{
    [SerializeField] private GameObject _player;
    [SerializeField] private CameraController _camController;
    [SerializeField] private CameraDizziness _camDizziness;

    [SerializeField] private PlayableDirector _playableDirector;
    [SerializeField] private AnimationClip _wakeUpClip;
    [SerializeField] private DialogueSequence _dialogues;
    [SerializeField] private InteractablePills _pills;

    public WaitForSeconds _waitForSeconds2 = new(2f);

    public IEnumerator Start()
    {
        _camDizziness.SetDizziness(true);

        DayManager.Instance.SetPlayerActive(false);
        _camController.enabled = false;

        if (DebugManager.SkipAnimations)
        {
            _playableDirector.time = _playableDirector.duration - DebugManager.Instance.AnimSkipOffset;
            _playableDirector.Evaluate();
        }

        _playableDirector.Play();
        yield return new WaitUntil(() => _playableDirector.state != PlayState.Playing);

        _camController.enabled = true;
        DayManager.Instance.SetPlayerActive(true);

        yield return StartCoroutine(DialogueManager.Instance.PlaySequence(_dialogues));

        UIManager.Instance.ShowObjective("- Find something to feel better");

        yield return _waitForSeconds2;
        _pills.Activate();
    }
}