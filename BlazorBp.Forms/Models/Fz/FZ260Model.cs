// <copyright file="FZ260Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Fz;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using BlazorSpa.Core.Models;
using CSBP.Services.Apis.Models;
using CSBP.Services.Apis.Models.Views;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das modale Formular FZ260 Fahrradstand.
/// </summary>
[Serializable]
public class FZ260Model : PageModelBase
{
  /// <summary>Holt oder setzt Nr..</summary>
  [Display(Name = "Fahrradstand-Nr.", Description = "Fahrradstand-Nr.")]
  //// [Required(ErrorMessage = "Nr. muss angegeben werden.")]
  public string? Nummer { get; set; }

  /// <summary>Holt oder setzt die Auswahlliste von Fahrrad.</summary>
  public List<ListItem>? AuswahlFahrrad { get; set; } = default!;

  /// <summary>Holt oder setzt Fahrrad.</summary>
  [Display(Name = "_Fahrrad", Description = "Fahrrad")]
  [Required(ErrorMessage = "Fahrrad muss angegeben werden.")]
  public string? Fahrrad { get; set; }

  /// <summary>Holt oder setzt Datum.</summary>
  [Display(Name = "_Datum", Description = "Datum")]
  [Required(ErrorMessage = "Datum muss angegeben werden.")]
  public DateTime? Datum { get; set; }

  /// <summary>Holt oder setzt die Fahrradstand-Nr.</summary>
  [Display(Name = "_Nr.", Description = "Nr. bei mehreren Touren pro Tag.")]
  //// [Required(ErrorMessage = "Datum muss angegeben werden.")]
  public int UnterNr { get; set; }

  /// <summary>Holt oder setzt Zähler.</summary>
  [Display(Name = "_Zähler", Description = "Zählerstand")]
  //// [Required(ErrorMessage = "Zähler muss angegeben werden.")]
  public decimal? Zaehler { get; set; }

  /// <summary>Holt oder setzt Km.</summary>
  [Display(Name = "_Km", Description = "Tages- oder Wochen-km")]
  //// [Required(ErrorMessage = "Km muss angegeben werden.")]
  public decimal? Km { get; set; }

  /// <summary>Holt oder setzt Schnitt.</summary>
  [Display(Name = "_Schnitt", Description = "Durchschnittsgeschwindigkeit")]
  //// [Required(ErrorMessage = "Schnitt muss angegeben werden.")]
  public decimal? Schnitt { get; set; }

  /// <summary>Holt oder setzt Beschreibung.</summary>
  [Display(Name = "_Beschreibung", Description = "Beschreibung")]
  [MaxLength(255, ErrorMessage = "Beschreibung darf maximal {1} Zeichen lang sein.")]
  public string? Beschreibung { get; set; }

  /// <summary>Holt oder setzt Angelegt.</summary>
  [Display(Name = "Angelegt", Description = "Datum, Uhrzeit und Benutzer, der die Daten angelegt hat")]
  public string? Angelegt { get; set; }

  /// <summary>Holt oder setzt Geändert.</summary>
  [Display(Name = "Geändert", Description = "Datum, Uhrzeit und Benutzer, der die Daten geändert hat")]
  public string? Geaendert { get; set; }

  /// <summary>Holt oder setzt OK.</summary>
  [Display(Name = "_OK", Description = "Dialog mit Speichern schließen")]
  public string? Ok { get; set; }

  /// <summary>Holt oder setzt Abbrechen.</summary>
  [Display(Name = "Abbre_chen", Description = "Dialog ohne Speichern schließen")]
  public string? Abbrechen { get; set; }

  /// <summary>Kopiert die Werte in ein Model.</summary>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  /// <returns>Das kopierte Model.</returns>
  public VFzFahrradstand To(ServiceDaten daten) => new()
  {
    Mandant_Nr = daten.MandantNr,
    Fahrrad_Uid = Fahrrad,
    Datum = Datum ?? daten.Heute,
    Nr = UnterNr,
    Zaehler_km = Zaehler ?? 0,
    Periode_km = Km ?? 0,
    Periode_Schnitt = Functions.Round(Schnitt) ?? 0,
    Beschreibung = Beschreibung,
  };

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  public void From(FzFahrradstand m) =>
  (
    Nummer,
    Fahrrad,
    Datum,
    UnterNr,
    Zaehler,
    Km,
    Schnitt,
    Beschreibung,
    Angelegt, Geaendert
  ) = (
    m.Fahrrad_Uid,
    m.Fahrrad_Uid,
    m.Datum,
    m.Nr,
    m.Zaehler_km,
    m.Periode_km,
    m.Periode_Schnitt,
    m.Beschreibung,
    ModelBase.FormatDateOf(m.Angelegt_Am, m.Angelegt_Von), ModelBase.FormatDateOf(m.Geaendert_Am, m.Geaendert_Von)
  );

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  public void SetMhrf(DialogTypeEnum mode)
  {
    if (mode == New || mode == Copy)
    {
      UnterNr = 0;
    }
    if (mode == New)
    {
      Datum = DateTime.Today;
    }
    SetMandatoryHiddenReadonly(nameof(Fahrrad), true, false, mode != New, false);
    SetMandatoryHiddenReadonly(nameof(Datum), true, false, mode != New && mode != Copy, false);
    SetMandatoryHiddenReadonly(nameof(UnterNr), false, false, true, false);
    SetMandatoryHiddenReadonly(nameof(Zaehler), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Km), true, false, mode == Delete, mode == New || mode == Edit);
    SetMandatoryHiddenReadonly(nameof(Schnitt), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Beschreibung), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
  }
}
