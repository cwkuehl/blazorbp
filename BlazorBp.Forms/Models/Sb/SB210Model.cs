// <copyright file="SB210Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using System.Text;
using BlazorSpa.Base;
using BlazorSpa.Core.Base;
using BlazorSpa.Core.Models;
using CSBP.Services.Apis.Models;
using CSBP.Services.Apis.Services;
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
  [Required(ErrorMessage = "Geburtsname muss angegeben werden.")]
  [MaxLength(50, ErrorMessage = "Geburtsname darf maximal {1} Zeichen lang sein.")]
  public string? Geburtsname { get; set; }

  /// <summary>Holt oder setzt Vornamen.</summary>
  [Display(Name = "_Vornamen", Description = "Vornamen")]
  [MaxLength(50, ErrorMessage = "Vornamen darf maximal {1} Zeichen lang sein.")]
  public string? Vorname { get; set; }

  /// <summary>Holt oder setzt Name.</summary>
  [Display(Name = "_Name", Description = "Nachname")]
  [MaxLength(50, ErrorMessage = "Name darf maximal {1} Zeichen lang sein.")]
  public string? Name { get; set; }

  /// <summary>Holt oder setzt die Liste von Bildern.</summary>
  public List<ByteDaten>? ListeBilder { get; set; }

  /// <summary>Holt oder setzt die Liste von Geschlecht.</summary>
  public List<ListItem>? AuswahlGeschlecht { get; set; }

  /// <summary>Holt oder setzt Geschlecht.</summary>
  [Display(Name = "Geschlecht", Description = "Geschlecht des Ahnen")]
  [Required(ErrorMessage = "Geschlecht muss angegeben werden.")]
  public string? Geschlecht { get; set; }

  /// <summary>Holt oder setzt Bilddaten.</summary>
  [Display(Name = "Bilddaten", Description = "Daten zu den Ahnen-Bildern")]
  [MaxLength(25500, ErrorMessage = "Bilddaten darf maximal {1} Zeichen lang sein.")]
  public string? Bilddaten { get; set; }

  /// <summary>Holt oder setzt Geboren.</summary>
  [Display(Name = "Geboren", Description = "Geburtsdatum")]
  [MaxLength(50, ErrorMessage = "Geboren darf maximal {1} Zeichen lang sein.")]
  public string? Geburtsdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "Bemerkung zur Geburt")]
  [MaxLength(25500, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Geburtsbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Geburtsort")]
  [MaxLength(120, ErrorMessage = "Ort darf maximal {1} Zeichen lang sein.")]
  public string? Geburtsort { get; set; }

  /// <summary>Holt oder setzt Getauft.</summary>
  [Display(Name = "Getauft", Description = "Taufdatum")]
  [MaxLength(50, ErrorMessage = "Getauft darf maximal {1} Zeichen lang sein.")]
  public string? Taufdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "Bemerkung zur Taufe")]
  [MaxLength(25500, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Taufbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Taufort")]
  [MaxLength(120, ErrorMessage = "Ort darf maximal {1} Zeichen lang sein.")]
  public string? Taufort { get; set; }

  /// <summary>Holt oder setzt Gestorben.</summary>
  [Display(Name = "Gestorben", Description = "Todesdatum")]
  [MaxLength(50, ErrorMessage = "Gestorben darf maximal {1} Zeichen lang sein.")]
  public string? Todesdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "Bemerkung zum Tod")]
  [MaxLength(25500, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Todesbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Todesort")]
  [MaxLength(120, ErrorMessage = "Ort darf maximal {1} Zeichen lang sein.")]
  public string? Todesort { get; set; }

  /// <summary>Holt oder setzt Begraben.</summary>
  [Display(Name = "Begraben", Description = "Begräbnisdatum")]
  [MaxLength(50, ErrorMessage = "Begraben darf maximal {1} Zeichen lang sein.")]
  public string? Begraebnisdatum { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "Bemerkung zum Begräbnis")]
  [MaxLength(25500, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Begraebnisbem { get; set; }

  /// <summary>Holt oder setzt Ort.</summary>
  [Display(Name = "Ort", Description = "Begräbnisort")]
  [MaxLength(120, ErrorMessage = "Ort darf maximal {1} Zeichen lang sein.")]
  public string? Begraebnisort { get; set; }

  /// <summary>Holt oder setzt Konfession.</summary>
  [Display(Name = "_Konfession", Description = "Konfession")]
  [MaxLength(20, ErrorMessage = "Konfession darf maximal {1} Zeichen lang sein.")]
  public string? Konfession { get; set; }

  /// <summary>Holt oder setzt Bemerkung.</summary>
  [Display(Name = "Bemerkung", Description = "Bemerkung zum Ahn")]
  [MaxLength(255, ErrorMessage = "Bemerkung darf maximal {1} Zeichen lang sein.")]
  public string? Bemerkung { get; set; }

  /// <summary>Holt oder setzt Titel.</summary>
  [Display(Name = "_Titel", Description = "Titel")]
  [MaxLength(50, ErrorMessage = "Titel darf maximal {1} Zeichen lang sein.")]
  public string? Titel { get; set; }

  /// <summary>Holt oder setzt Ehegatte(n).</summary>
  [Display(Name = "Ehegatte(n)", Description = "Ehegatte(n)")]
  public string? Gatte { get; set; }

  /// <summary>Holt oder setzt Neuer Gatte.</summary>
  [Display(Name = "Neuer Gatte", Description = "Gatte-Nr.")]
  [MaxLength(50, ErrorMessage = "Neuer Gatte darf maximal {1} Zeichen lang sein.")]
  public string? GatteNr { get; set; }

  /// <summary>Holt oder setzt Vater.</summary>
  [Display(Name = "Vater", Description = "Vater")]
  public string? Vater { get; set; }

  /// <summary>Holt oder setzt Neuer Vater.</summary>
  [Display(Name = "Neuer Vater", Description = "Vater-Nr.")]
  [MaxLength(50, ErrorMessage = "Neuer Vater darf maximal {1} Zeichen lang sein.")]
  public string? VaterNr { get; set; }

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "Mutter", Description = "Mutter")]
  public string? Mutter { get; set; }

  /// <summary>Holt oder setzt Neue Mutter.</summary>
  [Display(Name = "Neue Mutter", Description = "Mutter-Nr.")]
  [MaxLength(50, ErrorMessage = "Neue Mutter darf maximal {1} Zeichen lang sein.")]
  public string? MutterNr { get; set; }

  /// <summary>Holt oder setzt die Auswahlliste von Quelle.</summary>
  public List<ListItem>? AuswahlQuelle { get; set; } = default!;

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

  /// <summary>Holt oder setzt Angelegt.</summary>
  [Display(Name = "Angelegt", Description = "Datum, Uhrzeit und Benutzer, der die Daten angelegt hat")]
  public string? Angelegt { get; set; }

  /// <summary>Holt oder setzt Geändert.</summary>
  [Display(Name = "Geändert", Description = "Datum, Uhrzeit und Benutzer, der die Daten geändert hat")]
  public string? Geaendert { get; set; }

  /// <summary>Holt oder setzt OK.</summary>
  [Display(Name = "_OK", Description = "Dialog mit Speichern schließen")]
  public string? Ok { get; set; }

  /// <summary>Holt oder setzt Bild Hinzufügen.</summary>
  [Display(Name = "Bild _Hinzufügen", Description = "Bild hinzufügen")]
  public string? Hinzufuegen { get; set; }

  /// <summary>Holt oder setzt Abbrechen.</summary>
  [Display(Name = "Abbre_chen", Description = "Dialog ohne Speichern schließen")]
  public string? Abbrechen { get; set; }

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  /// <param name="service">Service für Stammbaum-Operationen.</param>
  public void From(SbPerson m, ServiceDaten daten, IPedigreeService service)
  {
    var gatte = new StringBuilder();
    var r = service.GetSpouseList(daten, m.Uid); // alle Ehegatten
    if (r.Ok && r?.Ergebnis != null)
    {
      foreach (var p in r.Ergebnis)
        Functions.Append(gatte, "; ", p.AncestorName);
    }
    Nummer = m.Uid;
    Geburtsname = m.Geburtsname;
    Vorname = m.Vorname;
    Name = m.Name;
    Geschlecht = m.Geschlecht;
    var r0 = service.GetBytes(daten, m.Uid);
    Bilddaten = "";
    if (r0.Ok && r0?.Ergebnis != null)
    {
      ListeBilder ??= new();
      ListeBilder.Clear();
      foreach (var b in r0.Ergebnis)
      {
        // AppendImage(b.Bytes, b.Metadaten);
        ListeBilder.Add(b);
        Bilddaten = Functions.Append(Bilddaten, Konstanten.CrLf, b.Metadaten);
      }
      //// ListeBilder = r0?.Ergebnis;
    }
    Geburtsdatum = m.Birthdate;
    Geburtsort = m.Birthplace;
    Geburtsbem = m.Birthmemo;
    Taufdatum = m.Christdate;
    Taufort = m.Christplace;
    Taufbem = m.Christmemo;
    Todesdatum = m.Deathdate;
    Todesort = m.Deathplace;
    Todesbem = m.Deathmemo;
    Begraebnisdatum = m.Burialdate;
    Begraebnisort = m.Burialplace;
    Begraebnisbem = m.Burialmemo;
    Konfession = m.Konfession;
    Titel = m.Titel;
    Bemerkung = m.Bemerkung;
    Gatte = gatte.ToString();
    Vater = Functions.AhnString(m.Father?.Uid, m.Father?.Geburtsname, m.Father?.Vorname);
    Mutter = Functions.AhnString(m.Mother?.Uid, m.Mother?.Geburtsname, m.Mother?.Vorname);
    if (DialogType == DialogTypeEnum.Copy)
    {
      GatteNr = m.Uid;
      VaterNr = m.Father?.Uid;
      MutterNr = m.Mother?.Uid;
    }
    Status1 = Funktionen.ToString(m.Status1);
    Status2 = Funktionen.ToString(m.Status2);
    Status3 = Funktionen.ToString(m.Status3);
    Angelegt = ModelBase.FormatDateOf(m.Angelegt_Am, m.Angelegt_Von);
    Geaendert = ModelBase.FormatDateOf(m.Geaendert_Am, m.Geaendert_Von);
  }

  /// <summary>Kopiert die Werte in ein Model.</summary>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  /// <returns>Das kopierte Model.</returns>
  public SbPerson To(ServiceDaten daten)
  {
    var v = new SbPerson
    {
      Mandant_Nr = daten.MandantNr,
      Uid = Nummer,
      Geburtsname = Geburtsname,
      Vorname = Vorname,
      Name = Name,
      Geschlecht = Geschlecht,
      Bemerkung = Bemerkung,
      Birthdate = Geburtsdatum,
      Birthplace = Geburtsort,
      Birthmemo = Geburtsbem,
      Christdate = Taufdatum,
      Christplace = Taufort,
      Christmemo = Taufbem,
      Deathdate = Todesdatum,
      Deathplace = Todesort,
      Deathmemo = Todesbem,
      Burialdate = Begraebnisdatum,
      Burialplace = Begraebnisort,
      Burialmemo = Begraebnisbem,
      Konfession = Konfession,
      Titel = Titel,
      Status1 = Functions.ToInt32(Status1),
      Status2 = Functions.ToInt32(Status2),
      Status3 = Functions.ToInt32(Status3),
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
    if (mode == New)
    {
      Geschlecht = CSBP.Services.Apis.Enums.GenderEnum.MAENNLICH.ToString();
    }
    SetMandatoryHiddenReadonly(nameof(Nummer), false, false, true, false);
    SetMandatoryHiddenReadonly(nameof(Geburtsname), true, false, mode == Delete, mode == New || mode == Copy);
    SetMandatoryHiddenReadonly(nameof(Vorname), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Name), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Geschlecht), true, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Bilddaten), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Geburtsdatum), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Geburtsbem), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Geburtsort), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Taufdatum), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Taufbem), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Taufort), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Todesdatum), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Todesbem), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Todesort), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Begraebnisdatum), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Begraebnisbem), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Begraebnisort), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Konfession), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Bemerkung), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Titel), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Gatte), false, false, true, false);
    SetMandatoryHiddenReadonly(nameof(GatteNr), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Vater), false, false, true, false);
    SetMandatoryHiddenReadonly(nameof(VaterNr), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Mutter), false, false, true, false);
    SetMandatoryHiddenReadonly(nameof(MutterNr), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Quelle), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Status1), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Status2), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Status3), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
    SetMandatoryHiddenReadonly(nameof(Hinzufuegen), false, mode == Delete, false, false);
    SetMandatoryHiddenReadonly(nameof(Abbrechen), false, false, false, false);
  }
}
