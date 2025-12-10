using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeLanguage : MonoBehaviour
{
    [SerializeField] private string _language;
    private Button _button;
    private void Awake()
    {
        this._button = GetComponent<Button>();
        _button.onClick.AddListener(MakeChange);
    }

    private void MakeChange()
    {
        Main.i18n.ChangeLanguage(_language);
    }
}
