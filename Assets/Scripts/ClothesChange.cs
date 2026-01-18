using UnityEngine;

public class ClothesChange : MonoBehaviour
{
    public GameObject[] oldClothes;
    public GameObject[] newClothes;
    public GameObject shoe;
    public void ChangeClothes()
    {
        for (int i = 0; i < oldClothes.Length; i++)
        {
            oldClothes[i].SetActive(false);
            newClothes[i].SetActive(true);
        }
        if(shoe != null)
        {
            shoe.SetActive(false);
        }
    }

}
