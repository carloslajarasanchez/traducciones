using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TranslatableItem : MonoBehaviour
{
    private TextMeshProUGUI _text;
    [SerializeField] private string _key;

    private Dictionary<string, string> _marks = new Dictionary<string, string>();
    private void Awake()
    {
        this._text = GetComponent<TextMeshProUGUI>();
        Main.CustomEvents.OnLanguageChanged.AddListener(UpdateText);

        this._marks.Add("##name##", Main.Player.Name);
        this._marks.Add("##points##", Main.Player.Points.ToString());
    }
    // Start is called before the first frame update
    void Start()
    {
        UpdateText();
    }

    private void UpdateText()
    {
        //this._text.text = Main.i18n.Get(this._key);
        //Una forma para meter variables en los textos
        //this._text.text = string.Format(Main.i18n.Get(_key), "Alfonso", "100");

        var value = Main.i18n.Get(this._key);

        if (value.Contains("##"))
        {
            foreach (var item in this._marks)
            {
                value = value.Replace(item.Key, item.Value);
            }
        }
       
        this._text.text = value;

        // Marcas en el Json
        // Se deberia crear una clase con un diccionario de marcas que cambie los valores de las marcas por su valor de variable en unity
        /*

        if (value.Contains("##"))
        {

            value.Replace("##nombre##", Main.Player.Name);
            value.Replace("##puntos##", Main.Player.Points);
        }*/

        

    }
}
