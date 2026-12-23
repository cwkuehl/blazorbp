// <copyright file="SB410Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das nicht modale Formular SB410 Quellen.
/// </summary>
[Serializable]
public class SB410Model : PageModelBase
{
  /// <summary>Holt oder setzt Nr..</summary>
  [Display(Name = "Nr.", Description = "Quellen-Nr.")]
  public string? Nummer { get; set; }

  /// <summary>Holt oder setzt Autor.</summary>
  [Display(Name = "_Autor", Description = "Autor")]
  [Required(ErrorMessage = "Autor muss angegeben werden.")]
  [MaxLength(255, ErrorMessage = "Autor darf maximal {1} Zeichen lang sein.")]
  public string? Autor { get; set; }

  /// <summary>Holt oder setzt Beschreibung.</summary>
  [Display(Name = "_Beschreibung", Description = "Beschreibung oder Titel")]
  [Required(ErrorMessage = "Beschreibung muss angegeben werden.")]
  [MaxLength(255, ErrorMessage = "Beschreibung darf maximal {1} Zeichen lang sein.")]
  public string? Beschreibung { get; set; }

  /// <summary>Holt oder setzt Zitat.</summary>
  [Display(Name = "_Zitat", Description = "")]
  [MaxLength(25500, ErrorMessage = "Zitat darf maximal {1} Zeichen lang sein.")]
  public string? Zitat { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "_Bemerkung", Description = "")]
  [MaxLength(25500, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Bemerkung { get; set; }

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

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  public void From(SbQuelle m) =>
  (
    Nummer,
    Autor,
    Beschreibung,
    Zitat,
    Bemerkung,
    Angelegt,
    Geaendert
  ) = (
    m.Uid,
    m.Autor,
    m.Beschreibung,
    m.Zitat,
    m.Bemerkung,
    ModelBase.FormatDateOf(m.Angelegt_Am, m.Angelegt_Von),
    ModelBase.FormatDateOf(m.Geaendert_Am, m.Geaendert_Von)
  );

  /// <summary>Kopiert die Werte in ein Model.</summary>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  /// <returns>Das kopierte Model.</returns>
  public SbQuelle To(ServiceDaten daten)
  {
    var v = new SbQuelle
    {
      Mandant_Nr = daten.MandantNr,
      Uid = Nummer,
      Autor = Autor,
      Beschreibung = Beschreibung,
      Zitat = Zitat,
      Bemerkung = Bemerkung,
    };
    return v;
  }

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  public void SetMhrf(DialogTypeEnum mode)
  {
    if (mode == New || mode == Copy)
    {
      Nummer = "";
    }
    SetMandatoryHiddenReadonly(nameof(Nummer), false, false, true, false);
    SetMandatoryHiddenReadonly(nameof(Autor), true, false, mode == Delete, mode != Delete);
    SetMandatoryHiddenReadonly(nameof(Beschreibung), true, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Zitat), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Bemerkung), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
    SetMandatoryHiddenReadonly(nameof(Abbrechen), false, false, false, false);
  }
}
