using UnityEngine;
using Unity.XR.CoreUtils; // Pour accéder au XR Origin

public class ChaiseAssise : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("Glisse ici ton XR Origin (XR Rig) de la scène")]
    public XROrigin xrOrigin;

    [Tooltip("Le point vide placé sur l'assise, orienté face à l'écran")]
    public Transform pointAssis;

    [Tooltip("Optionnel : le CharacterController du XR Origin (pour éviter les collisions avec la chaise)")]
    public CharacterController characterController;

    [Tooltip("Optionnel : l'objet qui gère le déplacement (Locomotion System) à couper quand on est assis")]
    public GameObject locomotionSystem;

    // Mémorise la position du joueur avant de s'asseoir
    private Vector3 positionPrecedente;
    private Quaternion rotationPrecedente;
    private bool estAssis = false;

    // À appeler depuis l'événement Select Entered (clic VR) de la chaise
    public void BasculerAssis()
    {
        if (xrOrigin == null || pointAssis == null) return;

        if (!estAssis)
        {
            Asseoir();
        }
        else
        {
            SeLever();
        }
    }

    private void Asseoir()
    {
        // 1. Sauvegarder où était le joueur
        positionPrecedente = xrOrigin.transform.position;
        rotationPrecedente = xrOrigin.transform.rotation;

        // 2. Désactiver la physique de marche et le déplacement
        if (characterController != null) characterController.enabled = false;
        if (locomotionSystem != null) locomotionSystem.SetActive(false);

        Debug.Log("Téléportation vers : " + pointAssis.position);
        
        // 3. Aligner la caméra/rig sur le point assis
        xrOrigin.transform.SetPositionAndRotation(pointAssis.position, pointAssis.rotation);

        estAssis = true;
    }

    private void SeLever()
    {
        // 1. Remettre le joueur à sa position précédente
        xrOrigin.transform.SetPositionAndRotation(positionPrecedente, rotationPrecedente);

        // 2. Réactiver la physique et le déplacement
        if (characterController != null) characterController.enabled = true;
        if (locomotionSystem != null) locomotionSystem.SetActive(true);

        estAssis = true ? false : false;
        estAssis = false;
    }
}