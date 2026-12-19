using UnityEngine;

public class TaperClavier : MonoBehaviour
{
    [SerializeField] private Transform avantBrasGauche;
    [SerializeField] private Transform avantBrasDroit;
    [SerializeField] private Transform brasGauche;
    [SerializeField] private Transform brasDroit;
    [SerializeField] private Transform tete;
    [SerializeField] private Transform _personnage;
    [SerializeField] private Transform _buste;
    [SerializeField] private Transform _mainGauche;
    [SerializeField] private Transform _mainDroite;
    [SerializeField] private Transform[] _doigtsGauche;
    [SerializeField] private Transform[] _doigtsDroit;
    [SerializeField] private BoxCollider _bureau;
    [SerializeField] private BoxCollider _ordinateur;
    [SerializeField, Min(0.03f)] private float _amortissement = 0.15f;

    private Quaternion _reposBuste;
    private Quaternion _reposTete;
    private Bras _gauche;
    private Bras _droit;
    private float _temps;
    private float _poidsGauche;
    private float _poidsDroit;

    private sealed class Bras
    {
        public readonly Transform haut, avant, main;
        public readonly Transform[] doigts;
        public readonly Quaternion reposHaut, reposAvant, reposMain;

        public Bras(Transform haut, Transform avant, Transform main, Transform[] doigts)
        {
            this.haut = haut;
            this.avant = avant;
            this.main = main;
            this.doigts = doigts;
            reposHaut = haut.localRotation;
            reposAvant = avant.localRotation;
            reposMain = main.localRotation;
        }

        public void Repos()
        {
            haut.localRotation = reposHaut;
            avant.localRotation = reposAvant;
            main.localRotation = reposMain;
        }
    }

    private void Awake()
    {
        if (_personnage == null || brasGauche == null || brasDroit == null || avantBrasGauche == null || avantBrasDroit == null || _mainGauche == null || _mainDroite == null)
        {
            enabled = false;
            return;
        }
        _gauche = new Bras(brasGauche, avantBrasGauche, _mainGauche, _doigtsGauche);
        _droit = new Bras(brasDroit, avantBrasDroit, _mainDroite, _doigtsDroit);
        if (_buste != null) _reposBuste = _buste.localRotation;
        if (tete != null) _reposTete = tete.localRotation;
    }

    private void OnDisable()
    {
        if (_gauche == null) return;
        if (_buste != null) _buste.localRotation = _reposBuste;
        if (tete != null) tete.localRotation = _reposTete;
        _gauche.Repos();
        _droit.Repos();
    }

    [SerializeField] private Transform _cibleGauche;
    [SerializeField] private Transform _cibleDroite;
    [SerializeField] private AudioSource _voix;
    [SerializeField] private GameObject _sousTitre;
    [SerializeField] private SkinnedMeshRenderer _visage;
    private int _sourireIndex = -1;
    private float _sourireRepos;
    private float _finBonjour;
    private float _bonjour;

    public void Saluer()
    {
        if (Time.time < _finBonjour) return;
        _finBonjour = Time.time + Mathf.Max(2.5f, _voix != null && _voix.clip != null ? _voix.clip.length : 0f);
        if (_voix != null && _voix.clip != null) _voix.Play();
        if (_sousTitre != null) _sousTitre.SetActive(true);
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;
        _temps += dt;
        bool accueil = Time.time < _finBonjour;
        if (!accueil && _sousTitre != null && _sousTitre.activeSelf) _sousTitre.SetActive(false);
        _bonjour = Mathf.MoveTowards(_bonjour, accueil ? 1f : 0f, dt * 3f);
        float accueilDoux = Mathf.SmoothStep(0f, 1f, _bonjour);
        float souffle = Mathf.Sin(_temps * 1.45f);
        if (_buste != null) _buste.localRotation = _reposBuste * Quaternion.Euler(souffle * 0.55f - accueilDoux * 2f, 0f, 0f);
        if (tete != null)
        {
            tete.localRotation = _reposTete;
            Tourner(tete, -11f * accueilDoux + (1f - accueilDoux) * 5f, -10f * accueilDoux, -2f * accueilDoux);
        }
        if (_visage != null)
        {
            if (_sourireIndex < 0)
            {
                _sourireIndex = _visage.sharedMesh.GetBlendShapeIndex("mouthcorners_height");
                if (_sourireIndex >= 0) _sourireRepos = _visage.GetBlendShapeWeight(_sourireIndex);
            }
            if (_sourireIndex >= 0) _visage.SetBlendShapeWeight(_sourireIndex, Mathf.Lerp(_sourireRepos, 65f, accueilDoux));
        }
        Frapper(_gauche, _cibleGauche, 0f, accueilDoux);
        Frapper(_droit, _cibleDroite, 2.2f, accueilDoux);
    }

    private void Frapper(Bras bras, Transform cible, float phase, float accueil)
    {
        bras.Repos();
        if (cible == null) return;
        Quaternion orientationMain = bras.main.rotation;
        float tap = 0.5f + 0.5f * Mathf.Sin(_temps * (17.6f + phase) + phase + 0.5f * Mathf.Sin(_temps * 5f));
        Vector3 destination = cible.position + Vector3.up * ((0.006f + 0.011f * tap) * (1f - accueil) + 0.018f * accueil);
        destination += _personnage.right * (0.009f * Mathf.Sin(_temps * 3.7f + phase) * (1f - accueil));
        Vector3 epaule = bras.haut.position;
        Vector3 coudeRepos = bras.avant.position - epaule;
        float haut = coudeRepos.magnitude;
        float bas = Vector3.Distance(bras.avant.position, bras.main.position);
        Vector3 direction = (destination - epaule).normalized;
        if (haut < 0.001f || bas < 0.001f || direction == Vector3.zero) return;
        float d = Mathf.Clamp(Vector3.Distance(destination, epaule), Mathf.Abs(haut - bas) + 0.002f, haut + bas - 0.002f);
        Vector3 cote = Vector3.ProjectOnPlane(-_personnage.up + _personnage.right * (phase == 0f ? -0.5f : 0.5f), direction).normalized;
        float avance = (haut * haut - bas * bas + d * d) / (2f * d);
        Vector3 coude = epaule + direction * avance + cote * Mathf.Sqrt(Mathf.Max(0f, haut * haut - avance * avance));
        bras.haut.rotation = Quaternion.FromToRotation(coudeRepos, coude - epaule) * bras.haut.rotation;
        bras.avant.rotation = Quaternion.FromToRotation(bras.main.position - bras.avant.position, epaule + direction * d - bras.avant.position) * bras.avant.rotation;
        bras.main.rotation = orientationMain;
        Tourner(bras.main, (2f - 4f * tap) * (1f - accueil), 0f, 0f);
        if (!Libre(bras)) bras.Repos();
    }

    private static float Geste(float t, float debut, float duree)
    {
        float x = Mathf.Clamp01((t - debut) / duree);
        float arc = Mathf.Sin(Mathf.PI * x);
        return arc * arc;
    }

    private void Animer(Bras bras, float poids, float cote, float souffle)
    {
        Poser(bras, poids, cote, souffle, 1f);
        if (Libre(bras)) return;
        float min = 0f;
        float max = 1f;
        for (int i = 0; i < 6; i++)
        {
            float milieu = (min + max) * 0.5f;
            Poser(bras, poids, cote, souffle, milieu);
            if (Libre(bras)) min = milieu;
            else max = milieu;
        }
        Poser(bras, poids, cote, souffle, min);
    }

    private void Poser(Bras bras, float poids, float cote, float souffle, float gain)
    {
        bras.Repos();
        float ouverture = Mathf.Abs(poids);
        Tourner(bras.haut, -3.7f * ouverture * gain, 4.1f * cote * poids * gain, souffle * 0.55f * gain);
        Tourner(bras.avant, (-13.5f * ouverture + souffle * 0.72f) * gain, 9f * cote * poids * gain, 0f);
        Vector3 axeAvantBras = (bras.main.position - bras.avant.position).normalized;
        bras.main.rotation = Quaternion.AngleAxis(cote * poids * gain * 13f, axeAvantBras) * bras.main.rotation;
        Tourner(bras.main, 5.2f * poids * gain, 3.5f * cote * poids * gain, 0f);
    }

    private void Tourner(Transform os, float inclinaison, float lacet, float roulis)
    {
        Quaternion repere = _personnage.rotation;
        os.rotation = repere * Quaternion.Euler(inclinaison, lacet, roulis) * Quaternion.Inverse(repere) * os.rotation;
    }

    private bool Libre(Bras bras)
    {
        if (Bloque(bras.avant.position, 0.03f) || Bloque(Vector3.Lerp(bras.avant.position, bras.main.position, 0.5f), 0.034f) || Bloque(bras.main.position, 0.033f)) return false;
        if (bras.doigts != null)
            foreach (Transform doigt in bras.doigts)
                if (doigt != null && Bloque(doigt.position, 0.022f)) return false;
        return true;
    }

    private bool Bloque(Vector3 point, float marge) => DansVolume(_bureau, point, marge) || DansVolume(_ordinateur, point, marge);

    private static bool DansVolume(BoxCollider boite, Vector3 point, float marge)
    {
        if (boite == null) return false;
        Transform repere = boite.transform;
        Vector3 echelle = repere.lossyScale;
        Vector3 limite = boite.size * 0.5f + new Vector3(marge / echelle.x, marge / echelle.y, marge / echelle.z);
        Vector3 p = repere.InverseTransformPoint(point) - boite.center;
        return Mathf.Abs(p.x) < limite.x && Mathf.Abs(p.y) < limite.y && Mathf.Abs(p.z) < limite.z;
    }
}
