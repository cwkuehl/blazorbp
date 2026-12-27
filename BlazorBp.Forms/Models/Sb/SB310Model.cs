// <copyright file="SB310Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das nicht modale Formular SB310 Familien.
/// </summary>
[Serializable]
public class SB310Model : PageModelBase
{
  /// <summary>Holt oder setzt Nr..</summary>
  [Display(Name = "Nr.", Description = "Familien-Nr.")]
  //// [Required(ErrorMessage = "Nr. muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Nr. darf maximal {1} Zeichen lang sein.")]
  public string? Nummer { get; set; }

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

  /// <summary>Holt oder setzt OK.</summary>
  [Display(Name = "_OK", Description = "Dialog mit Speichern schließen")]
  //// [Required(ErrorMessage = "OK muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "OK darf maximal {1} Zeichen lang sein.")]
  public string? Ok { get; set; }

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
      // TODO Nummer = "";
    }
    if (mode == New)
    {
      // TODO Thema = null;
    }
    // TODO SetMandatoryHiddenReadonly(nameof(Nummer), true, false, true, false);
    // SetMandatoryHiddenReadonly(nameof(Thema), true, false, mode == Delete, mode == New);
    // SetMandatoryHiddenReadonly(nameof(Nummer), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Vater), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Mutter), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Heiratsdatum), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Heiratsort), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Heiratsbem), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Angelegt), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Geaendert), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Kinder), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Kind), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Ok), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Hinzufuegen), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Entfernen), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Abbrechen), false, false, mode == Delete, false);

    // SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New || mode == Copy, true);
    // SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New || mode == Copy, true);
    // SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
  }
}
