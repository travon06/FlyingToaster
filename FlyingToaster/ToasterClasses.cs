namespace FlyingToaster;

/// <summary>
/// Modelliert einen Toaster mit den Prinzipien der objektorientierten Programmierung.
/// Attribute: Farbe, Schaechte, AnzahlToasts, ToastZustand, Toastzeit
/// Methoden:  ToastReintun, Toasten, ToastAuswerfen, ToastZeitEinstellen
/// </summary>
public class Toaster
{
    // Nur-Lese-Attribute (werden ausschliesslich im Konstruktor gesetzt)
    private readonly string _color;
    private readonly int _slots;

    // Zustandsattribute (intern veraenderbar durch Methoden)
    private int _toastCount;
    private int _toastState;
    private int _toastTime;

    /// <summary>Farbe des Toasters (nur lesbar).</summary>
    public string ColorName => _color;

    /// <summary>Anzahl der Toastschaechte (nur lesbar).</summary>
    public int Slots => _slots;

    /// <summary>Aktuelle Anzahl der eingelegten Toasts (nur lesbar).</summary>
    public int ToastCount => _toastCount;

    /// <summary>
    /// Toast-Zustand: 0 = ungetoastet, 1 = leicht getoastet,
    ///                2 = stark getoastet, 3 = verbrannt (nur lesbar).
    /// </summary>
    public int ToastState => _toastState;

    /// <summary>Toastdauer in Sekunden (les- und schreibbar).</summary>
    public int ToastTime
    {
        get => _toastTime;
        set => _toastTime = value;
    }

    /// <summary>
    /// Konstruktor: Erstellt einen neuen Toaster.
    /// </summary>
    /// <param name="slots">Anzahl der Toastschaechte.</param>
    /// <param name="color">Farbe des Toasters.</param>
    public Toaster(int slots, string color)
    {
        _slots = slots;
        _color = color;
        _toastCount = 0;
        _toastState = 0;
        _toastTime = 0;
    }

    /// <summary>
    /// Legt die angegebene Anzahl Toasts in den Toaster ein.
    /// Gibt eine Fehlermeldung zurueck, falls nicht genug Platz vorhanden ist.
    /// </summary>
    /// <param name="count">Anzahl der einzulegenden Toasts.</param>
    public virtual string InsertToast(int count)
    {
        if (count <= 0)
            return "Error: Count must be greater than 0.";

        int freeSlots = _slots - _toastCount;
        if (count > freeSlots)
            return $"Not enough space! Only {freeSlots} slot(s) available.";

        _toastCount += count;
        _toastState = 0;   // neu eingelegte Toasts sind ungetoastet
        return $"OK! {count} toast(s) inserted. Currently {_toastCount} toast(s) in the toaster.";
    }

    /// <summary>
    /// Startet den Toastvorgang. Der Toast-Zustand wird aus der eingestellten Zeit berechnet:
    /// Zeit &lt;= 0 s: ungetoastet | &lt;= 15 s: leicht | &lt;= 30 s: stark | &gt; 30 s: verbrannt.
    /// </summary>
    public virtual string Toast()
    {
        if (_toastCount == 0)
            return "Cannot toast – no toast in the toaster!";

        if (_toastTime <= 0)
            _toastState = 0;
        else if (_toastTime <= 15)
            _toastState = 1;
        else if (_toastTime <= 30)
            _toastState = 2;
        else
            _toastState = 3;

        return $"Done! {_toastCount} toast(s) are {GetStateText()}.";
    }

    /// <summary>
    /// Wirft alle Toasts aus dem Toaster aus.
    /// </summary>
    public virtual string EjectToast()
    {
        if (_toastCount == 0)
            return "Toaster is already empty.";

        int ejected = _toastCount;
        _toastCount = 0;
        _toastState = 0;
        return $"{ejected} toast(s) ejected – toaster is now empty.";
    }

    /// <summary>
    /// Stellt die Toastdauer in Sekunden ein.
    /// </summary>
    /// <param name="seconds">Toastdauer in Sekunden.</param>
    public void SetToastTime(int seconds)
    {
        _toastTime = seconds;
    }

    /// <summary>Gibt den Text fuer den aktuellen Toast-Zustand zurueck.</summary>
    protected string GetStateText() => _toastState switch
    {
        0 => "raw",
        1 => "lightly toasted",
        2 => "heavily toasted",
        3 => "burnt",
        _ => "unknown"
    };

    /// <summary>Gibt eine lesbare Zusammenfassung des Toaster-Zustands zurueck.</summary>
    public override string ToString() =>
        $"Toaster [Color: {_color}, Slots: {_slots}, " +
        $"Toasts: {_toastCount}, State: {GetStateText()}, Time: {_toastTime} s]";
}

/// <summary>
/// Erbt von Toaster und erweitert ihn um einen Temperatursensor.
/// Bei einer Temperatur ueber 500 °C wird der Toastvorgang mit Fehlermeldung abgebrochen.
/// </summary>
public class SuperToaster : Toaster
{
    private double _temperature;

    /// <summary>Aktuelle Temperatur des SuperToasters in °C (les- und schreibbar).</summary>
    public double Temperature
    {
        get => _temperature;
        set => _temperature = value;
    }

    /// <summary>
    /// Konstruktor: Erstellt einen neuen SuperToaster.
    /// </summary>
    /// <param name="slots">Anzahl der Toastschaechte.</param>
    /// <param name="color">Farbe des SuperToasters.</param>
    public SuperToaster(int slots, string color) : base(slots, color)
    {
        _temperature = 20.0;   // Raumtemperatur als Startwert
    }

    /// <summary>
    /// Ueberschreibt Toasten() – bricht bei mehr als 500 °C den Vorgang ab.
    /// </summary>
    public override string Toast()
    {
        if (_temperature > 500)
            return $"ERROR: Temperature ({_temperature:F1} °C) exceeds 500 °C! Toasting process aborted for safety reasons.";

        return base.Toast();
    }

    /// <summary>Gibt eine lesbare Zusammenfassung des SuperToaster-Zustands zurueck.</summary>
    public override string ToString() =>
        $"SuperToaster [Color: {ColorName}, Slots: {Slots}, Toasts: {ToastCount}, State: {GetStateText()}, Time: {ToastTime} s, Temperature: {_temperature:F1} °C]";
}
