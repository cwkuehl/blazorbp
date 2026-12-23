// <copyright file="FZ350Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Fz;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Base;
using BlazorSpa.Core.Base;
using BlazorSpa.Core.Models;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das nicht modale Formular FZ350 Bücher.
/// </summary>
[Serializable]
public class FZ350Model : PageModelBase
{
  /// <summary>Holt oder setzt Nr.</summary>
  [Display(Name = "Nr.", Description = "Buch-Nr.")]
  public string? Nummer { get; set; }

  /// <summary>Holt oder setzt Titel.</summary>
  [Display(Name = "_Titel", Description = "Buchtitel")]
  [Required(ErrorMessage = "Titel muss angegeben werden.")]
  [MaxLength(255, ErrorMessage = "Titel darf maximal {1} Zeichen lang sein.")]
  public string? Titel { get; set; }

  /// <summary>Holt oder setzt Untertitel.</summary>
  [Display(Name = "_Untertitel", Description = "Buchuntertitel")]
  [MaxLength(255, ErrorMessage = "Untertitel darf maximal {1} Zeichen lang sein.")]
  public string? Untertitel { get; set; }

  /// <summary>Holt oder setzt die Auswahlliste von Autor.</summary>
  public List<ListItem>? AuswahlAutor { get; set; } = default!;

  /// <summary>Holt oder setzt Autor.</summary>
  [Display(Name = "_Autor", Description = "Buchautor")]
  [Required(ErrorMessage = "Autor muss angegeben werden.")]
  public string? Autor { get; set; }

  /// <summary>Holt oder setzt Neuer Autor.</summary>
  [Display(Name = "N_euer Autor", Description = "Neuen Autor erfassen")]
  public string? Autorneu { get; set; }

  /// <summary>Holt oder setzt die Auswahlliste von Serie.</summary>
  public List<ListItem>? AuswahlSerie { get; set; } = default!;

  /// <summary>Holt oder setzt Serie.</summary>
  [Display(Name = "_Serie", Description = "Buchserie")]
  [Required(ErrorMessage = "Serie muss angegeben werden.")]
  public string? Serie { get; set; }

  /// <summary>Holt oder setzt Neue Serie.</summary>
  [Display(Name = "Ne_ue Serie", Description = "Neue Serie erfassen")]
  public string? Serieneu { get; set; }

  /// <summary>Holt oder setzt Seriennummer.</summary>
  [Display(Name = "Seriennummer", Description = "Nr. innerhalb der Serie")]
  [MaxLength(5, ErrorMessage = "Seriennummer darf maximal {1} Zeichen lang sein.")]
  public string? Seriennummer { get; set; }

  /// <summary>Holt oder setzt Seiten.</summary>
  [Display(Name = "Seiten", Description = "Anzahl der Seiten")]
  [MaxLength(5, ErrorMessage = "Seiten darf maximal {1} Zeichen lang sein.")]
  public string? Seiten { get; set; }

  /// <summary>Holt oder setzt die Liste von Sprachen.</summary>
  public List<ListItem>? AuswahlSprache { get; set; }

  /// <summary>Holt oder setzt Sprache.</summary>
  [Display(Name = "Spr_ache", Description = "")]
  [Required(ErrorMessage = "Sprache muss angegeben werden.")]
  public string? Sprache { get; set; }

  /// <summary>Holt oder setzt Besitz.</summary>
  [Display(Name = "_Besitz", Description = "Gehört Ihnen das Buch?")]
  public bool Besitz { get; set; }

  /// <summary>Holt oder setzt Lesedatum.</summary>
  [Display(Name = "_Lesedatum", Description = "")]
  public DateTime? Lesedatum { get; set; }

  /// <summary>Holt oder setzt Hördatum.</summary>
  [Display(Name = "_Hördatum", Description = "")]
  public DateTime? Hoerdatum { get; set; }

  /// <summary>Holt oder setzt Notiz.</summary>
  [Display(Name = "Notiz", Description = "")]
  [MaxLength(25500, ErrorMessage = "Notiz darf maximal {1} Zeichen lang sein.")]
  public string? Notiz { get; set; }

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
  public FzBuch To(ServiceDaten daten)
  {
    return new FzBuch
    {
      Mandant_Nr = daten.MandantNr,
      Uid = Nummer,
      Titel = Titel,
      Untertitel = Untertitel,
      Autor_Uid = Autor,
      Serie_Uid = Serie,
      Seriennummer = Functions.ToInt32(Seriennummer),
      Seiten = Functions.ToInt32(Seiten),
      Sprache_Nr = Functions.ToInt32(Sprache),
      StatePossession = Besitz,
      StateRead = Lesedatum,
      StateHeard = Hoerdatum,
      Notiz = Notiz,
    };
  }

  /// <summary>Kopiert die Werte aus einem Model.</summary>
  /// <param name="m">Zu kopierendes Model.</param>
  public void From(FzBuch m) =>
  (
    Nummer,
    Titel,
    Untertitel,
    Autor,
    Serie,
    Seriennummer,
    Seiten,
    Sprache,
    Besitz,
    Lesedatum,
    Hoerdatum,
    Notiz,
    Angelegt,
    Geaendert
  ) = (
    m.Uid,
    m.Titel,
    m.Untertitel,
    m.Autor_Uid,
    m.Serie_Uid,
    Funktionen.ToString(m.Seriennummer == 0 ? (int?)null : m.Seriennummer),
    Funktionen.ToString(m.Seiten == 0 ? (int?)null : m.Seiten),
    Funktionen.ToString(m.Sprache_Nr),
    m.StatePossession,
    m.StateRead,
    m.StateHeard,
    m.Notiz,
    ModelBase.FormatDateOf(m.Angelegt_Am, m.Angelegt_Von),
    ModelBase.FormatDateOf(m.Geaendert_Am, m.Geaendert_Von)
  );

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  /// <param name="daten">Service-Daten für den Datenbankzugriff.</param>
  public void SetMhrf(DialogTypeEnum mode, ServiceDaten daten)
  {
    if (mode == New || mode == Copy)
    {
      Nummer = "";
      Lesedatum = daten.Heute;
    }
    SetMandatoryHiddenReadonly(nameof(Nummer), true, false, true, false);
    SetMandatoryHiddenReadonly(nameof(Titel), true, false, mode == Delete, mode == New);
    SetMandatoryHiddenReadonly(nameof(Untertitel), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Autor), true, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Autorneu), false, mode == Delete, false, false);
    SetMandatoryHiddenReadonly(nameof(Serie), true, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Serieneu), false, mode == Delete, false, false);
    SetMandatoryHiddenReadonly(nameof(Seriennummer), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Seiten), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Sprache), true, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Besitz), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Lesedatum), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Hoerdatum), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Notiz), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New || mode == Copy, true);
    SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
    SetMandatoryHiddenReadonly(nameof(Abbrechen), false, false, mode == Delete, false);
  }
}
