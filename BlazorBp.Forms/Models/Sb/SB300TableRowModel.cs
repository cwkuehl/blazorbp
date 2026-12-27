// <copyright file="SB300TableRowModel.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// TodoModel-Klasse für Formular SB300 Familien.
/// TODO Durch passendes Model ersetzen und löschen.
/// </summary>
[Serializable]
public class SB300TodoModel
{
  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Nummer")]
  public string? Nummer { get; set; }

  /// <summary>Holt oder setzt die Spalte Vater.</summary>
  public string? Vater { get; set; }

  /// <summary>Holt oder setzt die Spalte Mutter.</summary>
  public string? Mutter { get; set; }

  /// <summary>Holt oder setzt die Spalte Geheiratet.</summary>
  public string? Heiratsdatum { get; set; }

  /// <summary>Holt oder setzt die Spalte in.</summary>
  public string? Heiratsort { get; set; }

  /// <summary>Holt oder setzt die Spalte Bemerkung.</summary>
  public string? Heiratsbem { get; set; }

  /// <summary>Holt oder setzt die Spalte Kinder.</summary>
  public string? Kinder { get; set; }

  /// <summary>Holt oder setzt die Spalte Kind.</summary>
  public string? Kind { get; set; }

  /// <summary>Holt oder setzt die Spalte Hinzufügen.</summary>
  public string? Hinzufuegen { get; set; }

  /// <summary>Holt oder setzt die Spalte Entfernen.</summary>
  public string? Entfernen { get; set; }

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
/// Model-Klasse für eine Zeile in der Tabelle von Formular SB300 Familien.
/// </summary>
[Serializable]
public class SB300TableRowModel : TableRowModelBase
{
  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Nummer")]
  public string? Nummer
  {
    get { return Id; } set { Id = value; }
  }

  /// <summary>Holt oder setzt Vater.</summary>
  [Display(Name = "_Vater", Description = "Vater")]
  //// [Required(ErrorMessage = "Vater muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Vater darf maximal {1} Zeichen lang sein.")]
  public string? Vater { get; set; }

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "_Mutter", Description = "Mutter")]
  //// [Required(ErrorMessage = "Mutter muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Mutter darf maximal {1} Zeichen lang sein.")]
  public string? Mutter { get; set; }

  /// <summary>Holt oder setzt Geheiratet.</summary>
  [Display(Name = "Geheiratet", Description = "Hochzeitsdatum")]
  //// [Required(ErrorMessage = "Geheiratet muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Geheiratet darf maximal {1} Zeichen lang sein.")]
  public string? Heiratsdatum { get; set; }

  /// <summary>Holt oder setzt in.</summary>
  [Display(Name = "i_n", Description = "Hochzeitsort")]
  //// [Required(ErrorMessage = "in muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "in darf maximal {1} Zeichen lang sein.")]
  public string? Heiratsort { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "_Bemerkung", Description = "")]
  //// [Required(ErrorMessage = "Bemerkung muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Heiratsbem { get; set; }

  /// <summary>Holt oder setzt Kinder.</summary>
  [Display(Name = "_Kinder", Description = "Familien-Kinder")]
  //// [Required(ErrorMessage = "Kinder muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Kinder darf maximal {1} Zeichen lang sein.")]
  public string? Kinder { get; set; }

  /// <summary>Holt oder setzt Kind.</summary>
  [Display(Name = "K_ind", Description = "Kind zum Hinzufügen")]
  //// [Required(ErrorMessage = "Kind muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Kind darf maximal {1} Zeichen lang sein.")]
  public string? Kind { get; set; }

  /// <summary>Holt oder setzt Hinzufügen.</summary>
  [Display(Name = "_Hinzufügen", Description = "Kind zur Familie hinzufügen")]
  //// [Required(ErrorMessage = "Hinzufügen muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Hinzufügen darf maximal {1} Zeichen lang sein.")]
  public string? Hinzufuegen { get; set; }

  /// <summary>Holt oder setzt Entfernen.</summary>
  [Display(Name = "_Entfernen", Description = "Ausgewähltes Kind aus Familie entfernen")]
  //// [Required(ErrorMessage = "Entfernen muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Entfernen darf maximal {1} Zeichen lang sein.")]
  public string? Entfernen { get; set; }

  /// <summary>Holt oder setzt Angelegt am.</summary>
  [Display(Name = "Angelegt am", Description = "Der Zeitpunkt der Anlage")]
  //// [Required(ErrorMessage = "Angelegt am muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Angelegt am darf maximal {1} Zeichen lang sein.")]
  public DateTime? AngelegtAm { get; set; }

  /// <summary>Holt oder setzt Angelegt von.</summary>
  [Display(Name = "Angelegt von", Description = "Die Benutzer-ID der Anlage")]
  //// [Required(ErrorMessage = "Angelegt von muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Angelegt von darf maximal {1} Zeichen lang sein.")]
  public string? AngelegtVon { get; set; }

  /// <summary>Holt oder setzt Geändert am.</summary>
  [Display(Name = "Geändert am", Description = "Der Zeitpunkt der letzten Änderung")]
  //// [Required(ErrorMessage = "Geändert am muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Geändert am darf maximal {1} Zeichen lang sein.")]
  public DateTime? GeaendertAm { get; set; }

  /// <summary>Holt oder setzt Geändert von.</summary>
  [Display(Name = "Geändert von", Description = "Die Benutzer-ID der letzten Änderung")]
  //// [Required(ErrorMessage = "Geändert von muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Geändert von darf maximal {1} Zeichen lang sein.")]
  public string? GeaendertVon { get; set; }

  /// <summary>Kopiert die Werte in ein Model.</summary>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  /// <returns>Das kopierte Model.</returns>
  public SB300TodoModel To(ServiceDaten daten)
  {
    return new SB300TodoModel
    {
      // TODO Mandant_Nr = daten.MandantNr,
      Nummer = Nummer,
      Vater = Vater,
      Mutter = Mutter,
      Heiratsdatum = Heiratsdatum,
      Heiratsort = Heiratsort,
      Heiratsbem = Heiratsbem,
      Kinder = Kinder,
      Kind = Kind,
      Hinzufuegen = Hinzufuegen,
      Entfernen = Entfernen,
      Angelegt_Am = AngelegtAm,
      Angelegt_Von = AngelegtVon,
      Geaendert_Am = GeaendertAm,
      Geaendert_Von = GeaendertVon,
    };
  }

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  /// <returns>Das kopierte Model.</returns>
  public static SB300TableRowModel From(SB300TodoModel m)
  {
    return new SB300TableRowModel
    {
      Nummer = m.Nummer,
      Vater = m.Vater,
      Mutter = m.Mutter,
      Heiratsdatum = m.Heiratsdatum,
      Heiratsort = m.Heiratsort,
      Heiratsbem = m.Heiratsbem,
      Kinder = m.Kinder,
      Kind = m.Kind,
      Hinzufuegen = m.Hinzufuegen,
      Entfernen = m.Entfernen,
      AngelegtAm = m.Angelegt_Am,
      AngelegtVon = m.Angelegt_Von,
      GeaendertAm = m.Geaendert_Am,
      GeaendertVon = m.Geaendert_Von,
    };
  }
}
