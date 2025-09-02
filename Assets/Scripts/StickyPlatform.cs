using UnityEngine;

public class StickyPlatform : MonoBehaviour
{
    [SerializeField] private Transform player;
    private void OnTriggerEnter2D(Collider2D collider){
        
        Debug.Log(collider.name);

        if(collider.tag == "Player"){
            
            //transform.SetAsFirstSibling
            collider.transform.SetParent(transform);
        }

    }

    private void OnTriggerExit2D(Collider2D collider){
        if(collider.gameObject.CompareTag("Player")){
            collider.transform.SetParent(null);
        }

    }

}
