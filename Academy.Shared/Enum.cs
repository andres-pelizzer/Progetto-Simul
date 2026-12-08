using System.Text.Json.Serialization;

namespace Academy.Shared;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Ruolo { Dipendente, Referente }

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StatoAssegnazione { Assegnato, Completato, Scaduto, Annullato }