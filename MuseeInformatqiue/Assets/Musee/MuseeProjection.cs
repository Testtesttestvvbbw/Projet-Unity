using UnityEngine;

[RequireComponent(typeof(UnityEngine.Video.VideoPlayer))]
public sealed class MuseeProjection : MonoBehaviour
{
    private UnityEngine.Video.VideoPlayer _video;
    private bool _lecture;
    private bool _preparation;
    private bool _terminee;

    private void Awake() => _video = GetComponent<UnityEngine.Video.VideoPlayer>();

    private void OnEnable()
    {
        _video.prepareCompleted += Pret;
        _video.loopPointReached += Fin;
        _video.errorReceived += Erreur;
    }

    private void OnDisable()
    {
        _video.prepareCompleted -= Pret;
        _video.loopPointReached -= Fin;
        _video.errorReceived -= Erreur;
        _preparation = false;
        _lecture = false;
        if (_video.isPlaying) _video.Pause();
    }

    public void Basculer()
    {
        _lecture = !_lecture;
        if (!_lecture)
        {
            if (_video.isPrepared) _video.Pause();
            return;
        }
        if (_video.isPrepared) Pret(_video);
        else if (!_preparation)
        {
            _preparation = true;
            _video.Prepare();
        }
    }

    private void Pret(UnityEngine.Video.VideoPlayer player)
    {
        _preparation = false;
        if (!_lecture) return;
        if (_terminee && player.canSetTime) player.time = 0;
        _terminee = false;
        player.Play();
    }

    private void Fin(UnityEngine.Video.VideoPlayer player)
    {
        if (player.isLooping) return;
        _terminee = true;
        _lecture = false;
    }

    private void Erreur(UnityEngine.Video.VideoPlayer player, string message)
    {
        _preparation = false;
        _lecture = false;
        Debug.LogWarning(message, this);
    }
}
