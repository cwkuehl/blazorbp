// <copyright file="FZ350Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Fz;

using System.ComponentModel.DataAnnotations;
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
  /// <summary>Holt oder setzt Nr..</summary>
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
  //// [Required(ErrorMessage = "Seriennummer muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Seriennummer darf maximal {1} Zeichen lang sein.")]
  public string? Seriennummer { get; set; }

  /// <summary>Holt oder setzt Seiten.</summary>
  [Display(Name = "Seiten", Description = "Anzahl der Seiten")]
  //// [Required(ErrorMessage = "Seiten muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Seiten darf maximal {1} Zeichen lang sein.")]
  public string? Seiten { get; set; }

  /// <summary>Holt oder setzt Sprache.</summary>
  [Display(Name = "Spr_ache", Description = "")]
  //// [Required(ErrorMessage = "Sprache muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Sprache darf maximal {1} Zeichen lang sein.")]
  public string? Sprache0 { get; set; }

  /// <summary>Holt oder setzt Deutsch.</summary>
  [Display(Name = "Deutsch", Description = "Deutsch")]
  //// [Required(ErrorMessage = "Deutsch muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Deutsch darf maximal {1} Zeichen lang sein.")]
  public string? Sprache1 { get; set; }

  /// <summary>Holt oder setzt Englisch.</summary>
  [Display(Name = "Englisch", Description = "Englisch")]
  //// [Required(ErrorMessage = "Englisch muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Englisch darf maximal {1} Zeichen lang sein.")]
  public string? Sprache2 { get; set; }

  /// <summary>Holt oder setzt Französisch.</summary>
  [Display(Name = "Französisch", Description = "Französisch")]
  //// [Required(ErrorMessage = "Französisch muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Französisch darf maximal {1} Zeichen lang sein.")]
  public string? Sprache3 { get; set; }

  /// <summary>Holt oder setzt Andere.</summary>
  [Display(Name = "Andere", Description = "Andere Sprache")]
  //// [Required(ErrorMessage = "Andere muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Andere darf maximal {1} Zeichen lang sein.")]
  public string? Sprache4 { get; set; }

  /// <summary>Holt oder setzt Besitz.</summary>
  [Display(Name = "_Besitz", Description = "Gehört Ihnen das Buch?")]
  //// [Required(ErrorMessage = "Besitz muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Besitz darf maximal {1} Zeichen lang sein.")]
  public string? Besitz { get; set; }

  /// <summary>Holt oder setzt Lesedatum.</summary>
  [Display(Name = "_Lesedatum", Description = "")]
  //// [Required(ErrorMessage = "Lesedatum muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Lesedatum darf maximal {1} Zeichen lang sein.")]
  public string? Lesedatum { get; set; }

  /// <summary>Holt oder setzt Hördatum.</summary>
  [Display(Name = "_Hördatum", Description = "")]
  //// [Required(ErrorMessage = "Hördatum muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Hördatum darf maximal {1} Zeichen lang sein.")]
  public string? Hoerdatum { get; set; }

  /// <summary>Holt oder setzt Notiz.</summary>
  [Display(Name = "Notiz", Description = "")]
  //// [Required(ErrorMessage = "Notiz muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Notiz darf maximal {1} Zeichen lang sein.")]
  public string? Notiz { get; set; }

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
    // TODO SetMandatoryHiddenReadonly(nameof(Nummer), true, false, true, false);
    // SetMandatoryHiddenReadonly(nameof(Thema), true, false, mode == Delete, mode == New);
    // SetMandatoryHiddenReadonly(nameof(Nummer), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Titel), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Untertitel), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Autor), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Autorneu), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Serie), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Serieneu), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Seriennummer), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Seiten), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Sprache0), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Sprache1), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Sprache2), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Sprache3), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Sprache4), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Besitz), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Lesedatum), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Hoerdatum), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Notiz), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Angelegt), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Geaendert), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Ok), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Abbrechen), false, false, mode == Delete, false);

    // SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New, true);
    // SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New, true);
    // SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
  }
}
