using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TranslatableItem : MonoBehaviour
{
    private TextMeshProUGUI _text;
    [SerializeField] private string _key;
    private void Awake()
    {
        this._text = GetComponent<TextMeshProUGUI>();
        Main.CustomEvents.OnLanguageChanged.AddListener(UpdateText);
    }
    // Start is called before the first frame update
    void Start()
    {
        UpdateText();
        Debug.Log(Main.i18n.Get("Inicio"));
    }

    private void UpdateText()
    {
        this._text.text = Main.i18n.Get(_key);
    }
}
