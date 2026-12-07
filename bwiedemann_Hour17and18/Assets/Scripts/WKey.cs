using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WKey : MonoBehaviour
{
    Animator m_Animator;

    void Start()
    {
        //Get the Animator attached to the GameObject you are intending to animate.
        m_Animator = gameObject.GetComponent<Animator>();
    }


    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.W))
        {
           m_Animator.SetTrigger("W");
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            m_Animator.SetTrigger("A");
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            m_Animator.SetTrigger("S");
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            m_Animator.SetTrigger("D");
        }
    }
}
