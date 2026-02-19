using UnityEngine;

public class Livro : MonoBehaviour
{

    public GameObject boladefogo;
    int mana = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && mana > 0)
        {
            Instantiate(boladefogo, transform.position, Quaternion.identity);
            mana--;
            Debug.Log("Mana Restante: " + mana);
        }
        else if (mana == 0)
        {
            Debug.Log("Sem Mana! Aperte 'R' para beber uma poção!");
 
        }
        
        if (Input.GetKeyDown(KeyCode.R))
            {
                mana = mana + 10;
                Debug.Log("Mana Restaurada!");
            }
    }
}
