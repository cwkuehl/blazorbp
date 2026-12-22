// <copyright file="SB400TableRowModel.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// TodoModel-Klasse für Formular SB400 Quellen.
/// TODO Durch passendes Model ersetzen und löschen.
/// </summary>
[Serializable]
public class SB400TodoModel
{
  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Nummer")]
  public string? Nummer { get; set; }

  /// <summary>Holt oder setzt die Spalte Autor.</summary>
  public string? Autor { get; set; }

  /// <summary>Holt oder setzt die Spalte Beschreibung.</summary>
  public string? Beschreibung { get; set; }

  /// <summary>Holt oder setzt die Spalte Zitat.</summary>
  public string? Zitat { get; set; }

  /// <summary>Holt oder setzt die Spalte Bemerkung.</summary>
  public string? Bemerkung { get; set; }

  /// <summary>Holt oder setzt die Spalte Angelegt_Am.</summary>
  public DateTime? Angelegt_Am { get; set; }

  /// <summary>Holt oder setzt die Spalte Angelegt_Von.</summary>
  public string? Angelegt_Von { get; set; }

  /// <summary>Holt oder setzt die Spalte Geaendert_Am.</summary>
  public DateTime? Geaendert_Am { get; set; }

  /// <summary>Holt oder setzt die Spalte Geaendert_Von.</summary>
  public string? Geaendert_Von { get; set; }
}

/// <summary>
/// Model-Klasse für eine Zeile in der Tabelle von Formular SB400 Quellen.
/// </summary>
[Serializable]
public class SB400TableRowModel : TableRowModelBase
{
  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Nummer")]
  public string? Nummer { get { return Id; } set { Id = value; } }

  /// <summary>Holt oder setzt Autor.</summary>
  [Display(Name = "_Autor", Description = "Autor")]
  public string? Autor { get; set; }

  /// <summary>Holt oder setzt Beschreibung.</summary>
  [Display(Name = "_Beschreibung", Description = "Beschreibung oder Titel")]
  public string? Beschreibung { get; set; }

  /// <summary>Holt oder setzt Zitat.</summary>
  [Display(Name = "_Zitat", Description = "")]
  public string? Zitat { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "_Bemerkung", Description = "")]
  public string? Bemerkung { get; set; }

  /// <summary>Holt oder setzt Angelegt am.</summary>
  [Display(Name = "Angelegt am", Description = "Der Zeitpunkt der Anlage")]
  public DateTime? AngelegtAm { get; set; }

  /// <summary>Holt oder setzt Angelegt von.</summary>
  [Display(Name = "Angelegt von", Description = "Die Benutzer-ID der Anlage")]
  public string? AngelegtVon { get; set; }

  /// <summary>Holt oder setzt Geändert am.</summary>
  [Display(Name = "Geändert am", Description = "Der Zeitpunkt der letzten Änderung")]
  public DateTime? GeaendertAm { get; set; }

  /// <summary>Holt oder setzt Geändert von.</summary>
  [Display(Name = "Geändert von", Description = "Die Benutzer-ID der letzten Änderung")]
  public string? GeaendertVon { get; set; }

  /// <summary>Kopiert die Werte in ein Model.</summary>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  /// <returns>Das kopierte Model.</returns>
  public SB400TodoModel To(ServiceDaten daten)
  {
    return new SB400TodoModel
    {
      Nummer = Nummer,
      Autor = Autor,
      Beschreibung = Beschreibung,
      Zitat = Zitat,
      Bemerkung = Bemerkung,
      Angelegt_Am = AngelegtAm,
      Angelegt_Von = AngelegtVon,
      Geaendert_Am = GeaendertAm,
      Geaendert_Von = GeaendertVon,
    };
  }

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  /// <returns>Das kopierte Model.</returns>
  public static SB400TableRowModel From(SB400TodoModel m)
  {
    return new SB400TableRowModel
    {
      Nummer = m.Nummer,
      Autor = m.Autor,
      Beschreibung = m.Beschreibung,
      Zitat = m.Zitat,
      Bemerkung = m.Bemerkung,
      AngelegtAm = m.Angelegt_Am,
      AngelegtVon = m.Angelegt_Von,
      GeaendertAm = m.Geaendert_Am,
      GeaendertVon = m.Geaendert_Von,
    };
  }
}
