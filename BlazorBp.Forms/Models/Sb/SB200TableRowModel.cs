// <copyright file="SB200TableRowModel.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;

/// <summary>
/// Model-Klasse für eine Zeile in der Tabelle von Formular SB200 Ahnen.
/// </summary>
[Serializable]
public class SB200TableRowModel : TableRowModelBase
{
  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Nummer")]
  public string? Nummer
  {
    get { return Id; } set { Id = value; }
  }

  /// <summary>Holt oder setzt Geburtsname.</summary>
  [Display(Name = "_Geburtsname", Description = "Geburtsname")]
  public string? Geburtsname { get; set; }

  /// <summary>Holt oder setzt Vornamen.</summary>
  [Display(Name = "_Vornamen", Description = "Vornamen")]
  public string? Vorname { get; set; }

  /// <summary>Holt oder setzt Name.</summary>
  [Display(Name = "_Name", Description = "Nachname")]
  public string? Name { get; set; }

  /// <summary>Holt oder setzt Geschlecht.</summary>
  [Display(Name = "Geschlecht", Description = "")]
  public string? Geschlecht { get; set; }

  /// <summary>Holt oder setzt Bilddaten.</summary>
  [Display(Name = "Bilddaten", Description = "")]
  public string? Bilddaten { get; set; }

  /// <summary>Holt oder setzt Geboren.</summary>
  [Display(Name = "Geboren", Description = "Geburtsdatum")]
  public string? Geburtsdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "")]
  public string? Geburtsbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Geburtsort")]
  public string? Geburtsort { get; set; }

  /// <summary>Holt oder setzt Getauft.</summary>
  [Display(Name = "Getauft", Description = "Taufdatum")]
  public string? Taufdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "")]
  public string? Taufbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Taufort")]
  public string? Taufort { get; set; }

  /// <summary>Holt oder setzt Gestorben.</summary>
  [Display(Name = "Gestorben", Description = "Todesdatum")]
  public string? Todesdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "")]
  public string? Todesbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Todesort")]
  public string? Todesort { get; set; }

  /// <summary>Holt oder setzt Begraben.</summary>
  [Display(Name = "Begraben", Description = "Begräbnisdatum")]
  public string? Begraebnisdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "")]
  public string? Begraebnisbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Begräbnisort")]
  public string? Begraebnisort { get; set; }

  /// <summary>Holt oder setzt Konfession.</summary>
  [Display(Name = "_Konfession", Description = "Konfession")]
  public string? Konfession { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "")]
  public string? Bemerkung { get; set; }

  /// <summary>Holt oder setzt Titel.</summary>
  [Display(Name = "_Titel", Description = "Titel")]
  public string? Titel { get; set; }

  /// <summary>Holt oder setzt Vater.</summary>
  [Display(Name = "Vater", Description = "Vater")]
  public string? Vater { get; set; }

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "Mutter", Description = "Mutter")]
  public string? Mutter { get; set; }

  /// <summary>Holt oder setzt Quelle.</summary>
  [Display(Name = "_Quelle", Description = "Quelle")]
  public string? Quelle { get; set; }

  /// <summary>Holt oder setzt Status 1.</summary>
  [Display(Name = "Status 1", Description = "Status 1")]
  public int Status1 { get; set; }

  /// <summary>Holt oder setzt Status 2.</summary>
  [Display(Name = "Status 2", Description = "Status 2")]
  public int Status2 { get; set; }

  /// <summary>Holt oder setzt Status 3.</summary>
  [Display(Name = "Status 3", Description = "Status 3")]
  public int Status3 { get; set; }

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
  public static SB200TableRowModel From(SbPerson m)
  {
    return new SB200TableRowModel
    {
      Nummer = m.Uid,
      Geburtsname = m.Geburtsname,
      Vorname = m.Vorname,
      Name = m.Name,
      Geschlecht = m.Geschlecht,
      //// TODO Bilddaten = m.Bilddaten,
      Geburtsdatum = m.Birthdate,
      Geburtsbem = m.Birthdate,
      Geburtsort = m.Birthplace,
      Taufdatum = m.Christdate,
      Taufbem = m.Christmemo,
      Taufort = m.Christplace,
      Todesdatum = m.Deathdate,
      Todesbem = m.Deathmemo,
      Todesort = m.Deathplace,
      Begraebnisdatum = m.Burialdate,
      Begraebnisbem = m.Burialmemo,
      Begraebnisort = m.Burialplace,
      Konfession = m.Konfession,
      Bemerkung = m.Bemerkung,
      Titel = m.Titel,
      Vater = Functions.AhnString(m.Father?.Uid, m.Father?.Geburtsname, m.Father?.Vorname),
      Mutter = Functions.AhnString(m.Mother?.Uid, m.Mother?.Geburtsname, m.Mother?.Vorname),
      Quelle = m.Quelle_Uid,
      Status1 = m.Status1,
      Status2 = m.Status2,
      Status3 = m.Status3,
      AngelegtAm = m.Angelegt_Am,
      AngelegtVon = m.Angelegt_Von,
      GeaendertAm = m.Geaendert_Am,
      GeaendertVon = m.Geaendert_Von,
    };
  }
}
