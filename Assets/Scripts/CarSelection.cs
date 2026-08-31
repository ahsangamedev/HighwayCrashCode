using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class CarSelection : MonoBehaviour
{
    [SerializeField] GameObject[] cars;

    int currentCarIndex = 0;


    // Start is called before the first frame update
    void Start()
    {

        Time.timeScale = 1f;
        ShowCar(currentCarIndex);
    }

    
    public void NextCar()
    {
        currentCarIndex += 1;
        if (currentCarIndex > cars.Length - 1)
        {
            currentCarIndex = 0;
        }
        ShowCar(currentCarIndex);
    }

    public void previousCar()
    {
        currentCarIndex -= 1;
        if(currentCarIndex < 0)
        {
            currentCarIndex = cars.Length - 1;
        }

        ShowCar(currentCarIndex);
    }

    void ShowCar(int index)
    {
        for (int i = 0; i < cars.Length; i++)          
        {
            cars[i].SetActive(i == index);      
        }
    }


    public void SelectCar()
    {
        

        PlayerPrefs.SetInt("CarIndexValue", currentCarIndex);
    }

}
