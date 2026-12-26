using UnityEngine;

public class ToiletMan : MonoBehaviour
{
    Animator animator;
    bool IsDead;
    PlayerController playerController;
    HealthManager healthManager;

    public SkinnedMeshRenderer ToiletFaceMesh;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        playerController = FindObjectOfType<PlayerController>();
        healthManager = playerController.GetComponent<HealthManager>();

        foreach (var item in GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            if(item.gameObject.name == "male_07_reference")
            {
              ToiletFaceMesh = item;
            }
            else if (item.gameObject.name == "toilet")
            {
              item.material.color = GameManger.Intce.GetToiletColor;  
            }
        }

        ToiletFaceMesh.material = GameManger.Intce.GetFaceMaterial;
    }

    public void Attack()
    {
      healthManager.Damage(25, true);
    }

}
