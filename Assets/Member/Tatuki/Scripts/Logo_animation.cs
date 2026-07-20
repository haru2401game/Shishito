using Microsoft.Unity.VisualStudio.Editor;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;



public class Logo_animation : MonoBehaviour
{
    [Tooltip("チームエンブレム")]
    [SerializeField] private Sprite[] _teamlogo;
    [SerializeField] private UnityEngine.UI.Image _image;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            StartCoroutine(LogoAnimation());
            Debug.Log("sceneの処理が開始された");
        }
    }
    IEnumerator LogoAnimation()
    {

            _image.sprite = _teamlogo[0];
            yield return new WaitForSeconds(1f);

            for (int i = 1; i < _teamlogo.Length; i++)
            {
                _image.sprite = _teamlogo[i];
                yield return new WaitForSeconds(0.1f);
            }

            yield return new WaitForSeconds(2f);
            SceneManager.LoadScene("TitleScene");

        }
    }



