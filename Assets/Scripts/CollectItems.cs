using TMPro;
using UnityEngine;

public class CollectItems : MonoBehaviour
{

    [SerializeField]private TextMeshProUGUI score;
    private int count = 0;
    private void OnTriggerEnter2D(Collider2D collider){
        if(collider.gameObject.CompareTag("Items")){
        Destroy(collider.gameObject);
        count++;
        }
        score.text = "Score : " + count;
        

    }
    
}
