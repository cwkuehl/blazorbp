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
  public string? Nummer { get { return Id; } set { Id = value; } }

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
  public string? Geschlecht0 { get; set; }

  /// <summary>Holt oder setzt männlich.</summary>
  [Display(Name = "männlich", Description = "männlich")]
  public string? Geschlecht1 { get; set; }

  /// <summary>Holt oder setzt weiblich.</summary>
  [Display(Name = "weiblich", Description = "weiblich")]
  public string? Geschlecht2 { get; set; }

  /// <summary>Holt oder setzt unbekannt.</summary>
  [Display(Name = "unbekannt", Description = "unbekannt")]
  public string? Geschlecht3 { get; set; }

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

  /// <summary>Holt oder setzt Ehegatte(n).</summary>
  [Display(Name = "Ehegatte(n)", Description = "Ehegatte(n)")]
  public string? Gatte { get; set; }

  /// <summary>Holt oder setzt Neuer Gatte.</summary>
  [Display(Name = "Neuer Gatte", Description = "Gatte-Nr.")]
  public string? GatteNr { get; set; }

  /// <summary>Holt oder setzt Vater.</summary>
  [Display(Name = "Vater", Description = "Vater")]
  public string? Vater { get; set; }

  /// <summary>Holt oder setzt Neuer Vater.</summary>
  [Display(Name = "Neuer Vater", Description = "Vater-Nr.")]
  public string? VaterNr { get; set; }

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "Mutter", Description = "Mutter")]
  public string? Mutter { get; set; }

  /// <summary>Holt oder setzt Neue Mutter.</summary>
  [Display(Name = "Neue Mutter", Description = "Mutter-Nr.")]
  public string? MutterNr { get; set; }

  /// <summary>Holt oder setzt Quelle.</summary>
  [Display(Name = "_Quelle", Description = "Quelle")]
  public string? Quelle { get; set; }

  /// <summary>Holt oder setzt Status 1.</summary>
  [Display(Name = "Status 1", Description = "Status 1")]
  public string? Status1 { get; set; }

  /// <summary>Holt oder setzt Status 2.</summary>
  [Display(Name = "Status 2", Description = "Status 2")]
  public string? Status2 { get; set; }

  /// <summary>Holt oder setzt Status 3.</summary>
  [Display(Name = "Status 3", Description = "Status 3")]
  public string? Status3 { get; set; }

  /// <summary>Holt oder setzt Bild Hinzufügen.</summary>
  [Display(Name = "Bild _Hinzufügen", Description = "Bild hinzufügen")]
  public string? Hinzufuegen { get; set; }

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
      // Geschlecht0 = m.Geschlecht0,
      // Geschlecht1 = m.Geschlecht1,
      // Geschlecht2 = m.Geschlecht2,
      // Geschlecht3 = m.Geschlecht3,
      // Bilddaten = m.Bilddaten,
      // Geburtsdatum = m.Geburtsdatum,
      // Geburtsbem = m.Geburtsbem,
      // Geburtsort = m.Geburtsort,
      // Taufdatum = m.Taufdatum,
      // Taufbem = m.Taufbem,
      // Taufort = m.Taufort,
      // Todesdatum = m.Todesdatum,
      // Todesbem = m.Todesbem,
      // Todesort = m.Todesort,
      // Begraebnisdatum = m.Begraebnisdatum,
      // Begraebnisbem = m.Begraebnisbem,
      // Begraebnisort = m.Begraebnisort,
      // Konfession = m.Konfession,
      // Bemerkung = m.Bemerkung,
      // Titel = m.Titel,
      // Gatte = m.Gatte,
      // GatteNr = m.GatteNr,
      // Vater = m.Vater,
      // VaterNr = m.VaterNr,
      // Mutter = m.Mutter,
      // MutterNr = m.MutterNr,
      // Quelle = m.Quelle,
      // Status1 = m.Status1,
      // Status2 = m.Status2,
      // Status3 = m.Status3,
      // Hinzufuegen = m.Hinzufuegen,
      AngelegtAm = m.Angelegt_Am,
      AngelegtVon = m.Angelegt_Von,
      GeaendertAm = m.Geaendert_Am,
      GeaendertVon = m.Geaendert_Von,
    };
  }
}
