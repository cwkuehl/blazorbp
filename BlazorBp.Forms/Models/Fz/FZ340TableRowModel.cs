// <copyright file="FZ340TableRowModel.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Fz;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Base;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für eine Zeile in der Tabelle von Formular FZ340 Bücher.
/// </summary>
[Serializable]
public class FZ340TableRowModel : TableRowModelBase
{
  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Nummer")]
  public string? Nummer
  {
    get { return Id; } set { Id = value; }
  }

  /// <summary>Holt oder setzt Titel.</summary>
  [Display(Name = "_Titel", Description = "Buchtitel")]
  public string? Titel { get; set; }

  /// <summary>Holt oder setzt Untertitel.</summary>
  [Display(Name = "_Untertitel", Description = "Buchuntertitel")]
  public string? Untertitel { get; set; }

  /// <summary>Holt oder setzt Autor.</summary>
  [Display(Name = "_Autor", Description = "Buchautor")]
  public string? Autor { get; set; }

  /// <summary>Holt oder setzt Serie.</summary>
  [Display(Name = "_Serie", Description = "Buchserie")]
  public string? Serie { get; set; }

  /// <summary>Holt oder setzt Seriennummer.</summary>
  [Display(Name = "Nr.", Description = "Nr. innerhalb der Serie")]
  public string? Seriennummer { get; set; }

  /// <summary>Holt oder setzt Seiten.</summary>
  [Display(Name = "Seiten", Description = "Anzahl der Seiten")]
  public string? Seiten { get; set; }

  /// <summary>Holt oder setzt Sprache.</summary>
  [Display(Name = "Spr_ache", Description = "")]
  public string? Sprache { get; set; }

  /// <summary>Holt oder setzt Besitz.</summary>
  [Display(Name = "_Besitz", Description = "Gehört Ihnen das Buch?")]
  public string? Besitz { get; set; }

  /// <summary>Holt oder setzt Lesedatum.</summary>
  [Display(Name = "_Lesedatum", Description = "")]
  public DateTime? Lesedatum { get; set; }

  /// <summary>Holt oder setzt Hördatum.</summary>
  [Display(Name = "_Hördatum", Description = "")]
  public DateTime? Hoerdatum { get; set; }

  /// <summary>Holt oder setzt Notiz.</summary>
  [Display(Name = "Notiz", Description = "")]
  public string? Notiz { get; set; }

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

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  /// <returns>Das kopierte Model.</returns>
  public static FZ340TableRowModel From(FzBuch m)
  {
    return new FZ340TableRowModel
    {
      Nummer = m.Uid,
      Titel = Functions.Left2(m.Titel),
      Untertitel = Functions.Left2(m.Untertitel),
      Autor = Functions.Left2(m.AuthorCompleteName),
      Serie = Functions.Left2(m.SeriesName),
      Seriennummer = Funktionen.ToString(m.Seriennummer == 0 ? (int?)null : m.Seriennummer),
      Seiten = Funktionen.ToString(m.Seiten == 0 ? (int?)null : m.Seiten),
      Sprache = Functions.Left2(m.Language),
      Besitz = m.StatePossession ? "x" : "",
      Lesedatum = m.StateRead,
      Hoerdatum = m.StateHeard,
      Notiz = Functions.Left2(m.Notiz),
      AngelegtAm = m.Angelegt_Am,
      AngelegtVon = m.Angelegt_Von,
      GeaendertAm = m.Geaendert_Am,
      GeaendertVon = m.Geaendert_Von,
    };
  }
}
