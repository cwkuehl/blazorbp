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
  public string? Vater { get; set; }

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "_Mutter", Description = "Mutter")]
  public string? Mutter { get; set; }

  /// <summary>Holt oder setzt Geheiratet.</summary>
  [Display(Name = "Geheiratet", Description = "Hochzeitsdatum")]
  public string? Heiratsdatum { get; set; }

  /// <summary>Holt oder setzt in.</summary>
  [Display(Name = "i_n", Description = "Hochzeitsort")]
  public string? Heiratsort { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "_Bemerkung", Description = "")]
  public string? Heiratsbem { get; set; }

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
  public static SB300TableRowModel From(SbFamilie m)
  {
    return new SB300TableRowModel
    {
      Nummer = m.Uid,
      Vater = m.FatherName,
      Mutter = m.MotherName,
      Heiratsdatum = m.Marriagedate,
      Heiratsort = m.Marriageplace,
      Heiratsbem = m.Marriagememo,
      AngelegtAm = m.Angelegt_Am,
      AngelegtVon = m.Angelegt_Von,
      GeaendertAm = m.Geaendert_Am,
      GeaendertVon = m.Geaendert_Von,
    };
  }
}
