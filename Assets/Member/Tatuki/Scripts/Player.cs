using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Collider")]
    [SerializeField] private GameObject _head;
    [SerializeField] private GameObject _leftarm;
    [SerializeField] private GameObject _rightarm;

    [Header("turn speed")]
    [SerializeField] private float _turnspeed = 1.1f;
    [SerializeField] private float _maxspeed = 15f;
    private float _currentspeed;

    //[Header("Impact Audio")]
    //[SerializeField] private audio


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (Keyboard.current.aKey.isPressed)
        {
            Debug.Log("現在、入力は受け付けている");
            _currentspeed = Mathf.MoveTowards(_currentspeed, _maxspeed, 1f * Time.deltaTime);
            _leftarm.transform.Rotate(0f, 0f, -_currentspeed);
            _rightarm.transform.Rotate(0f,0f,-_currentspeed);
        }

        else
        {
            _currentspeed -= Mathf.MoveTowards(_currentspeed, 0f, 1f * Time.deltaTime);
        }
    }


    private void OnCollisionEnter(UnityEngine.Collision collision)
    {
       
    }
}
