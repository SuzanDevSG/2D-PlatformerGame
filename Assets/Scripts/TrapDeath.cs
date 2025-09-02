using UnityEngine;

public class TrapDeath : MonoBehaviour
{
    [SerializeField] private GameObject Object;
    public SceneManage sceneManage;
    
    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.collider.CompareTag("Player")){
            //other.collider.enabled = false;
            Object.SetActive(false);
            sceneManage.Restart();
            
        }
    }
}
