using System.Collections.Generic;
using UnityEngine;

public class i18n
{
    private Dictionary<string,string> translationDictionary = new Dictionary<string,string>();
    
    public i18n(string language = "es")
    {
        this.ChangeLanguage(language);
    }

    public void ChangeLanguage(string language)
    {
        //Cargamos el idioma
        UnityEngine.TextAsset content = Resources.Load<UnityEngine.TextAsset>($"i18n/{language}");
        TranslationsDTO translationsDTO = JsonUtility.FromJson<TranslationsDTO>(content.text);// Convertimos los datos a TranslationsDTO

        this.translationDictionary = this.ConvertToDictionary(translationsDTO.translations);// Lo convertimos en Dictionary

        Main.CustomEvents.OnLanguageChanged.Invoke();// Invocamos el evento de cambiar language
    }

    private Dictionary<string, string> ConvertToDictionary(List<TranslateItem> translations)
    {
        Dictionary<string, string> result = new Dictionary<string, string>();

        foreach (var translation in translations)
        {
            if(!result.TryAdd(translation.key, translation.value))
            {
                //TODO; Escribe en el log el feedback
                Debug.LogError($"---ERROR PARA EL ESPABILADO DEL JSON DE TRADUCCIONES---\nClave duplicada: {translation.key}\nValor de la clave: {translation.value}");
            }
        }
        return result;
    }

    // Metodo que devuelve el value de una key del diccionario de traducciones
    public string Get(string key)
    {
        if(!this.translationDictionary.TryGetValue(key, out string value))
        {
            return key;
        }

        return value;
    }
}
