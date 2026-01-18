using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;


public class MenuPositions : MonoBehaviour
{
    private Vector3 MenuPositionA = new Vector3(0, 134.4f, 0);
    private Vector3 MenuPositionB = new Vector3(0, 186.5f, 0);
    private Vector3 MenuPositionD = new Vector3(0, -44.8f, 0);
    private Vector3 MenuPositionC = new Vector3(0, 57.7f, 0);
    private Vector3[] carouselPositions;
    private int lookie = 0;
    [SerializeField] private float lerpinTime;

    [SerializeField] private GameObject menu_A;
    [SerializeField] private GameObject menu_B;
    [SerializeField] private GameObject menu_D;
    [SerializeField] private GameObject menu_C;

    private CanvasGroup groupA;
    private CanvasGroup groupB;
    private CanvasGroup groupD;
    private CanvasGroup groupC;
    private CanvasGroup[] groups;

    private void Start()
    {
        groupA = menu_A.GetComponent<CanvasGroup>();
        groupB = menu_B.GetComponent<CanvasGroup>();
        groupD = menu_D.GetComponent<CanvasGroup>();
        groupC = menu_C.GetComponent<CanvasGroup>();
        groups = new CanvasGroup[4]{groupA, groupB, groupD, groupC};
        
        carouselPositions =  new Vector3[4] { MenuPositionA, MenuPositionB, MenuPositionD, MenuPositionC };
        transform.rotation = Quaternion.Euler(carouselPositions[lookie]);
    }
    
    private void Update()
    {
        //putting all this in Update is inefficient, but I don't have time to optimize it.

        //First check the input and deactivate the panels:
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            print(carouselPositions[lookie]);
            foreach (CanvasGroup group in groups)
            {
                group.alpha = 0;
                group.interactable = false;
            }
            lookie--;
        }
        else
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            print(carouselPositions[lookie]);
            foreach (CanvasGroup group in groups)
            {
                group.alpha = 0;
                group.interactable = false;
            }
            lookie++;
        }
        else
        {
            //do nothing
        }

        //wrap around for smooth sailing
        if (lookie > 3)
        {
            lookie = 0;
        }
        if (lookie < 0)
        {
            lookie = 3;
        }

        //and finally, reactivate just the one 
        switch (lookie)
        {
            case 0:
                groupA.alpha = 1;
                groupA.interactable = true;
                break;
            case 1:
                groupB.alpha = 1;
                groupB.interactable = true;
                break;
            case 2:
                groupD.alpha = 1;
                groupD.interactable = true;
                break;
            case 3:
                groupC.alpha = 1;
                groupC.interactable = true;
                break;
        }

        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(carouselPositions[lookie]), lerpinTime);
    }
}
