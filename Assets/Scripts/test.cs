using UnityEngine;
using UnityEngine.SceneManagement;

public class test : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("NextScene"))
        {
            SceneManager.LoadScene("Tester(Jonas)");
        }
    }
}
