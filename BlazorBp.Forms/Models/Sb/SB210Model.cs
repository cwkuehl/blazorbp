// <copyright file="SB210Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using BlazorSpa.Core.Models;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das nicht modale Formular SB210 Ahnen.
/// </summary>
[Serializable]
public class SB210Model : PageModelBase
{
  /// <summary>Holt oder setzt Nr..</summary>
  [Display(Name = "Nr.", Description = "Ahn-Nr.")]
  //// [Required(ErrorMessage = "Nr. muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Nr. darf maximal {1} Zeichen lang sein.")]
  public string? Nummer { get; set; }

  /// <summary>Holt oder setzt Geburtsname.</summary>
  [Display(Name = "_Geburtsname", Description = "Geburtsname")]
  //// [Required(ErrorMessage = "Geburtsname muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Geburtsname darf maximal {1} Zeichen lang sein.")]
  public string? Geburtsname { get; set; }

  /// <summary>Holt oder setzt Vornamen.</summary>
  [Display(Name = "_Vornamen", Description = "Vornamen")]
  //// [Required(ErrorMessage = "Vornamen muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Vornamen darf maximal {1} Zeichen lang sein.")]
  public string? Vorname { get; set; }

  /// <summary>Holt oder setzt Name.</summary>
  [Display(Name = "_Name", Description = "Nachname")]
  //// [Required(ErrorMessage = "Name muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Name darf maximal {1} Zeichen lang sein.")]
  public string? Name { get; set; }

  /// <summary>Holt oder setzt Bilder.</summary>
  [Display(Name = "Bilder", Description = "Bilder")]
  public string? Bilder { get; set; }

  /// <summary>Holt oder setzt die Liste von Geschlecht.</summary>
  public List<ListItem>? AuswahlGeschlecht { get; set; }

  /// <summary>Holt oder setzt Geschlecht.</summary>
  [Display(Name = "Geschlecht", Description = "Geschlecht des Ahnen")]
  [Required(ErrorMessage = "Geschlecht muss angegeben werden.")]
  public string? Geschlecht { get; set; }

  /// <summary>Holt oder setzt Bilddaten.</summary>
  [Display(Name = "Bilddaten", Description = "")]
  //// [Required(ErrorMessage = "Bilddaten muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Bilddaten darf maximal {1} Zeichen lang sein.")]
  public string? Bilddaten { get; set; }

  /// <summary>Holt oder setzt Geboren.</summary>
  [Display(Name = "Geboren", Description = "Geburtsdatum")]
  //// [Required(ErrorMessage = "Geboren muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Geboren darf maximal {1} Zeichen lang sein.")]
  public string? Geburtsdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "")]
  //// [Required(ErrorMessage = "Bemerkung muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Geburtsbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Geburtsort")]
  //// [Required(ErrorMessage = "Ort muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Ort darf maximal {1} Zeichen lang sein.")]
  public string? Geburtsort { get; set; }

  /// <summary>Holt oder setzt Getauft.</summary>
  [Display(Name = "Getauft", Description = "Taufdatum")]
  //// [Required(ErrorMessage = "Getauft muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Getauft darf maximal {1} Zeichen lang sein.")]
  public string? Taufdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "")]
  //// [Required(ErrorMessage = "Bemerkung muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Taufbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Taufort")]
  //// [Required(ErrorMessage = "Ort muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Ort darf maximal {1} Zeichen lang sein.")]
  public string? Taufort { get; set; }

  /// <summary>Holt oder setzt Gestorben.</summary>
  [Display(Name = "Gestorben", Description = "Todesdatum")]
  //// [Required(ErrorMessage = "Gestorben muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Gestorben darf maximal {1} Zeichen lang sein.")]
  public string? Todesdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "")]
  //// [Required(ErrorMessage = "Bemerkung muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Todesbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Todesort")]
  //// [Required(ErrorMessage = "Ort muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Ort darf maximal {1} Zeichen lang sein.")]
  public string? Todesort { get; set; }

  /// <summary>Holt oder setzt Begraben.</summary>
  [Display(Name = "Begraben", Description = "Begräbnisdatum")]
  //// [Required(ErrorMessage = "Begraben muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Begraben darf maximal {1} Zeichen lang sein.")]
  public string? Begraebnisdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "")]
  //// [Required(ErrorMessage = "Bemerkung muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Begraebnisbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Begräbnisort")]
  //// [Required(ErrorMessage = "Ort muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Ort darf maximal {1} Zeichen lang sein.")]
  public string? Begraebnisort { get; set; }

  /// <summary>Holt oder setzt Konfession.</summary>
  [Display(Name = "_Konfession", Description = "Konfession")]
  //// [Required(ErrorMessage = "Konfession muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Konfession darf maximal {1} Zeichen lang sein.")]
  public string? Konfession { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "")]
  //// [Required(ErrorMessage = "Bemerkung muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Bemerkung { get; set; }

  /// <summary>Holt oder setzt Titel.</summary>
  [Display(Name = "_Titel", Description = "Titel")]
  //// [Required(ErrorMessage = "Titel muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Titel darf maximal {1} Zeichen lang sein.")]
  public string? Titel { get; set; }

  /// <summary>Holt oder setzt Ehegatte(n).</summary>
  [Display(Name = "Ehegatte(n)", Description = "Ehegatte(n)")]
  //// [Required(ErrorMessage = "Ehegatte(n) muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Ehegatte(n) darf maximal {1} Zeichen lang sein.")]
  public string? Gatte { get; set; }

  /// <summary>Holt oder setzt Neuer Gatte.</summary>
  [Display(Name = "Neuer Gatte", Description = "Gatte-Nr.")]
  //// [Required(ErrorMessage = "Neuer Gatte muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Neuer Gatte darf maximal {1} Zeichen lang sein.")]
  public string? GatteNr { get; set; }

  /// <summary>Holt oder setzt Vater.</summary>
  [Display(Name = "Vater", Description = "Vater")]
  //// [Required(ErrorMessage = "Vater muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Vater darf maximal {1} Zeichen lang sein.")]
  public string? Vater { get; set; }

  /// <summary>Holt oder setzt Neuer Vater.</summary>
  [Display(Name = "Neuer Vater", Description = "Vater-Nr.")]
  //// [Required(ErrorMessage = "Neuer Vater muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Neuer Vater darf maximal {1} Zeichen lang sein.")]
  public string? VaterNr { get; set; }

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "Mutter", Description = "Mutter")]
  //// [Required(ErrorMessage = "Mutter muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Mutter darf maximal {1} Zeichen lang sein.")]
  public string? Mutter { get; set; }

  /// <summary>Holt oder setzt Neue Mutter.</summary>
  [Display(Name = "Neue Mutter", Description = "Mutter-Nr.")]
  //// [Required(ErrorMessage = "Neue Mutter muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Neue Mutter darf maximal {1} Zeichen lang sein.")]
  public string? MutterNr { get; set; }

  /// <summary>Holt oder setzt Quelle.</summary>
  [Display(Name = "_Quelle", Description = "Quelle")]
  //// [Required(ErrorMessage = "Quelle muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Quelle darf maximal {1} Zeichen lang sein.")]
  public string? Quelle { get; set; }

  /// <summary>Holt oder setzt Status 1.</summary>
  [Display(Name = "Status 1", Description = "Status 1")]
  //// [Required(ErrorMessage = "Status 1 muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Status 1 darf maximal {1} Zeichen lang sein.")]
  public string? Status1 { get; set; }

  /// <summary>Holt oder setzt Status 2.</summary>
  [Display(Name = "Status 2", Description = "Status 2")]
  //// [Required(ErrorMessage = "Status 2 muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Status 2 darf maximal {1} Zeichen lang sein.")]
  public string? Status2 { get; set; }

  /// <summary>Holt oder setzt Status 3.</summary>
  [Display(Name = "Status 3", Description = "Status 3")]
  //// [Required(ErrorMessage = "Status 3 muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Status 3 darf maximal {1} Zeichen lang sein.")]
  public string? Status3 { get; set; }

  /// <summary>Holt oder setzt Angelegt.</summary>
  [Display(Name = "Angelegt", Description = "Datum, Uhrzeit und Benutzer, der die Daten angelegt hat")]
  //// [Required(ErrorMessage = "Angelegt muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Angelegt darf maximal {1} Zeichen lang sein.")]
  public string? Angelegt { get; set; }

  /// <summary>Holt oder setzt Geändert.</summary>
  [Display(Name = "Geändert", Description = "Datum, Uhrzeit und Benutzer, der die Daten geändert hat")]
  //// [Required(ErrorMessage = "Geändert muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Geändert darf maximal {1} Zeichen lang sein.")]
  public string? Geaendert { get; set; }

  /// <summary>Holt oder setzt OK.</summary>
  [Display(Name = "_OK", Description = "Dialog mit Speichern schließen")]
  //// [Required(ErrorMessage = "OK muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "OK darf maximal {1} Zeichen lang sein.")]
  public string? Ok { get; set; }

  /// <summary>Holt oder setzt Bild Hinzufügen.</summary>
  [Display(Name = "Bild _Hinzufügen", Description = "Bild hinzufügen")]
  //// [Required(ErrorMessage = "Bild Hinzufügen muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Bild Hinzufügen darf maximal {1} Zeichen lang sein.")]
  public string? Hinzufuegen { get; set; }

  /// <summary>Holt oder setzt Abbrechen.</summary>
  [Display(Name = "Abbre_chen", Description = "Dialog ohne Speichern schließen")]
  //// [Required(ErrorMessage = "Abbrechen muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Abbrechen darf maximal {1} Zeichen lang sein.")]
  public string? Abbrechen { get; set; }

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  public void SetMhrf(DialogTypeEnum mode)
  {
    if (mode == New || mode == Copy)
    {
      Nummer = "";
    }
    if (mode == New)
    {
      Geschlecht = CSBP.Services.Apis.Enums.GenderEnum.MAENNLICH.ToString();
    }
    SetMandatoryHiddenReadonly(nameof(Nummer), false, false, true, false);
    SetMandatoryHiddenReadonly(nameof(Geburtsname), true, false, mode == Delete, mode == New || mode == Copy);
    SetMandatoryHiddenReadonly(nameof(Vorname), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Name), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Geschlecht), true, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Bilddaten), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Geburtsdatum), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Geburtsbem), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Geburtsort), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Taufdatum), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Taufbem), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Taufort), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Todesdatum), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Todesbem), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Todesort), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Begraebnisdatum), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Begraebnisbem), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Begraebnisort), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Konfession), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Bemerkung), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Titel), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Gatte), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(GatteNr), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Vater), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(VaterNr), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Mutter), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(MutterNr), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Quelle), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Status1), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Status2), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Status3), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Hinzufuegen), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
    SetMandatoryHiddenReadonly(nameof(Abbrechen), false, false, false, false);
  }
}
