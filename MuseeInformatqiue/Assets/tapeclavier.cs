using UnityEngine;

public class TaperClavier : MonoBehaviour
{
    public Transform avantBrasGauche;
    public Transform avantBrasDroit;
    public Transform brasGauche;
    public Transform brasDroit;
    public Transform tete;

    public float amplitude = 35f;
    public float vitesse = 12f;

    private Quaternion rotAvantBrasG;
    private Quaternion rotAvantBrasD;
    private Quaternion rotBrasG;
    private Quaternion rotBrasD;
    private Quaternion rotTete;

    void Start()
    {
        if (avantBrasGauche != null) rotAvantBrasG = avantBrasGauche.localRotation;
        if (avantBrasDroit != null) rotAvantBrasD = avantBrasDroit.localRotation;
        if (brasGauche != null) rotBrasG = brasGauche.localRotation;
        if (brasDroit != null) rotBrasD = brasDroit.localRotation;
        if (tete != null) rotTete = tete.localRotation;
    }

    void LateUpdate()
    {
        float mouvement = Mathf.Sin(Time.time * vitesse) * amplitude;

        if (avantBrasGauche != null)
            avantBrasGauche.localRotation = rotAvantBrasG * Quaternion.Euler(0f, mouvement, 0f);
        if (avantBrasDroit != null)
            avantBrasDroit.localRotation = rotAvantBrasD * Quaternion.Euler(0f, -mouvement, 0f);

        if (brasGauche != null)
            brasGauche.localRotation = rotBrasG * Quaternion.Euler(mouvement * 0.4f, 0f, 0f);
        if (brasDroit != null)
            brasDroit.localRotation = rotBrasD * Quaternion.Euler(-mouvement * 0.4f, 0f, 0f);

        if (tete != null)
            tete.localRotation = rotTete * Quaternion.Euler(0f, Mathf.Sin(Time.time * 2f) * 8f, 0f);
    }
}
