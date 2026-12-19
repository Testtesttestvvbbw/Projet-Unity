using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable))]
public sealed class RetourAuSocleXR : MonoBehaviour
{
    [SerializeField] private Transform _socle;
    private Rigidbody _corps;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable _prise;
    private bool _retour;

    private void Awake()
    {
        _corps = GetComponent<Rigidbody>();
        _prise = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
    }

    private void LateUpdate()
    {
        if (_prise.isSelected) { _retour = true; return; }
        if (!_retour || _socle == null) return;
        _retour = false;
        if (!_corps.isKinematic)
        {
            _corps.linearVelocity = Vector3.zero;
            _corps.angularVelocity = Vector3.zero;
        }
        _corps.isKinematic = true;
        _corps.position = _socle.position;
        _corps.rotation = _socle.rotation;
        transform.SetPositionAndRotation(_socle.position, _socle.rotation);
    }

    public void DemanderRetour() => _retour = true;
}
