using UnityEngine;
using TMPro;

public class ResourcesText : MonoBehaviour
{
    [SerializeField] private CurrencySystem currency;  // referencia al sistema de recursos
    [SerializeField] private TMP_Text label; // referencia al texto UI (TMP)

    private void Awake()
    {
        if (!label) label = GetComponent<TMP_Text>(); // si no se asignó, toma el TMP_Text del mismo objeto
    }

    private void OnEnable()  { currency.onChanged.AddListener(UpdateText); }  // suscribirse al evento
    private void OnDisable() { currency.onChanged.RemoveListener(UpdateText); } // desuscribirse

    private void Start()     { UpdateText(currency.Resources); } // inicializa el texto

    private void UpdateText(int value)
    {
        if (label) label.text = "Recursos: " + value;  // muestra el valor actual de recursos
    }
}
