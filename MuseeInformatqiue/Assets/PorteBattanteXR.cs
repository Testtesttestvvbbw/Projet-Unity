using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public sealed class PorteBattanteXR : MonoBehaviour
{
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable _poignee;
    [SerializeField] private Collider[] _cadre;
    [SerializeField] private float _angleOuvert = 94f;
    [SerializeField, Min(0.05f)] private float _amortissement = 0.22f;
    [SerializeField, Min(10f)] private float _vitesseMax = 85f;
    [SerializeField] private UnityEngine.Events.UnityEvent _ouvertureComplete = new UnityEngine.Events.UnityEvent();
    private bool _accueilEmis;

    private readonly Collider[] _contacts = new Collider[32];
    private Rigidbody _corps;
    private BoxCollider _battant;
    private BoxCollider _volumePoignee;
    private Vector3 _centrePoignee;
    private Vector3 _demiPoignee;
    private Quaternion _fermee;
    private float _angle;
    private float _vitesse;
    private bool _ouverte;

    private void Awake()
    {
        _corps = GetComponent<Rigidbody>();
        _battant = GetComponent<BoxCollider>();
        _fermee = _corps.rotation;
        if (_poignee != null && _poignee.TryGetComponent(out _volumePoignee))
        {
            Transform grip = _volumePoignee.transform;
            _centrePoignee = Quaternion.Inverse(_fermee) * (grip.TransformPoint(_volumePoignee.center) - _corps.position);
            _demiPoignee = Vector3.Scale(_volumePoignee.size, grip.lossyScale) * 0.5f;
        }
    }

    private void OnEnable()
    {
        if (_poignee != null) _poignee.selectEntered.AddListener(AuChoixPoignee);
    }

    private void OnDisable()
    {
        if (_poignee != null) _poignee.selectEntered.RemoveListener(AuChoixPoignee);
        _vitesse = 0f;
    }

    private void AuChoixPoignee(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args)
    {
        Basculer();
    }

    public UnityEngine.Events.UnityEvent OuvertureComplete => _ouvertureComplete;

    public void Basculer()
    {
        _ouverte = !_ouverte;
        _vitesse = 0f;
    }

    private void FixedUpdate()
    {
        float cible = _ouverte ? _angleOuvert : 0f;
        if (_angle == cible)
        {
            if (Quaternion.Angle(_corps.rotation, Rotation(cible)) > 0.15f) return;
            if (!_ouverte) _accueilEmis = false;
            else if (!_accueilEmis)
            {
                _accueilEmis = true;
                _ouvertureComplete.Invoke();
            }
            return;
        }
        float prochain = Mathf.SmoothDamp(_angle, cible, ref _vitesse, _amortissement, _vitesseMax, Time.fixedDeltaTime);
        if (Mathf.Abs(prochain - cible) < 0.04f) prochain = cible;
        float rayon = (_battant.center.x + _battant.size.x * 0.5f) * Mathf.Abs(transform.lossyScale.x);
        float marge = rayon * Mathf.Abs(prochain - _angle) * Mathf.Deg2Rad * 0.26f;
        if (Obstacle((prochain + _angle) * 0.5f, marge) || Obstacle(prochain, marge))
        {
            _vitesse = 0f;
            return;
        }
        _angle = prochain;
        _corps.MoveRotation(Rotation(prochain));
    }

    private Quaternion Rotation(float angle) => _fermee * Quaternion.Euler(0f, angle, 0f);

    private bool Obstacle(float angle, float marge)
    {
        Quaternion rotation = Rotation(angle);
        Vector3 taille = transform.lossyScale;
        Vector3 centre = _corps.position + rotation * Vector3.Scale(_battant.center, taille);
        Vector3 demi = Vector3.Scale(_battant.size, taille) * 0.5f;
        demi.x += marge;
        demi.z += marge;
        if (Chevauche(centre, demi, rotation)) return true;
        return _volumePoignee != null && Chevauche(_corps.position + rotation * _centrePoignee,
            _demiPoignee + new Vector3(marge, 0f, marge), rotation);
    }

    private bool Chevauche(Vector3 centre, Vector3 demi, Quaternion rotation)
    {
        int count = Physics.OverlapBoxNonAlloc(centre, demi, _contacts, rotation, ~0, QueryTriggerInteraction.Ignore);
        if (count == _contacts.Length) return true;
        for (int i = 0; i < count; i++)
        {
            Collider autre = _contacts[i];
            if (autre.attachedRigidbody == _corps || Physics.GetIgnoreLayerCollision(gameObject.layer, autre.gameObject.layer)) continue;
            bool estCadre = false;
            if (_cadre != null)
                for (int j = 0; j < _cadre.Length; j++)
                    if (_cadre[j] == autre) { estCadre = true; break; }
            if (!estCadre) return true;
        }
        return false;
    }
}
