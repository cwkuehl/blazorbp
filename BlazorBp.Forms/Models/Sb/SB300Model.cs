// <copyright file="SB300Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das Formular SB300 Familien.
/// </summary>
[Serializable]
public class SB300Model : PageModelBase
{
  /// <summary>Holt oder setzt Aktualisieren.</summary>
  [Display(Name = "Aktualisieren", Description = "Aktualisieren")]
  //// [Required(ErrorMessage = "Aktualisieren muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Aktualisieren darf maximal {1} Zeichen lang sein.")]
  public string? Refresh { get; set; }

  /// <summary>Holt oder setzt Familien.</summary>
  [Display(Name = "_Familien", Description = "Familien")]
  //// [Required(ErrorMessage = "Familien muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Familien darf maximal {1} Zeichen lang sein.")]
  public string? Familien { get; set; }

  /// <summary>Holt oder setzt Springe zu.</summary>
  [Display(Name = "Springe zu", Description = "")]
  //// [Required(ErrorMessage = "Springe zu muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Springe zu darf maximal {1} Zeichen lang sein.")]
  public string? Springen0 { get; set; }

  /// <summary>Holt oder setzt Vater.</summary>
  [Display(Name = "Vater", Description = "Springe zum Vater")]
  //// [Required(ErrorMessage = "Vater muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Vater darf maximal {1} Zeichen lang sein.")]
  public string? SpVater { get; set; }

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "Mutter", Description = "Springe zur Mutter")]
  //// [Required(ErrorMessage = "Mutter muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Mutter darf maximal {1} Zeichen lang sein.")]
  public string? SpMutter { get; set; }

  /// <summary>Holt oder setzt 1. Kind.</summary>
  [Display(Name = "1. Kind", Description = "Springe zum 1. Kind")]
  //// [Required(ErrorMessage = "1. Kind muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "1. Kind darf maximal {1} Zeichen lang sein.")]
  public string? SpKind { get; set; }

  /// <summary>Holt oder setzt Schließen.</summary>
  [Display(Name = "Schließen", Description = "Schließen")]
  //// [Required(ErrorMessage = "Schließen muss angegeben werden.")]
  //// [MaxLength(255, ErrorMessage = "Schließen darf maximal {1} Zeichen lang sein.")]
  public string? Schliessen { get; set; }

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  public void SetMhrf(DialogTypeEnum mode)
  {
    if (mode == New || mode == Copy)
    {
      // Nummer = "";
    }
    // TODO SetMandatoryHiddenReadonly(nameof(Nummer), true, false, true, false);
    // SetMandatoryHiddenReadonly(nameof(Thema), true, false, mode == Delete, mode == New);
    // SetMandatoryHiddenReadonly(nameof(Refresh), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Familien), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Springen0), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpVater), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpMutter), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(SpKind), false, false, mode == Delete, false);
    // SetMandatoryHiddenReadonly(nameof(Schliessen), false, false, mode == Delete, false);

    // SetMandatoryHiddenReadonly(nameof(Angelegt), false, mode == New || mode == Copy, true);
    // SetMandatoryHiddenReadonly(nameof(Geaendert), false, mode == New || mode == Copy, true);
    // SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
  }
}
