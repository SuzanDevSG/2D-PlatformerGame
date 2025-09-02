using UnityEngine;

public class Traps : MonoBehaviour
{
    [SerializeField] private GameObject Object;
    public LevelManager sceneManage;
    
    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.collider.CompareTag("Player")){
            //other.collider.enabled = false;
            Object.SetActive(false);
            sceneManage.Restart();
            
        }
    }
}
