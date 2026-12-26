using UnityEngine;

public sealed class CommandeInfoXR : MonoBehaviour
{
    [SerializeField] private GameObject _panneau;
    private float _prochainAppui;

    public void Basculer()
    {
        if (_panneau == null || Time.unscaledTime < _prochainAppui) return;
        _prochainAppui = Time.unscaledTime + 0.25f;
        _panneau.SetActive(!_panneau.activeSelf);
    }
}
