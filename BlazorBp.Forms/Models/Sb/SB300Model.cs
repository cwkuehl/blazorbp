// <copyright file="SB300Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das Formular SB300 Familien.
/// </summary>
[Serializable]
public class SB300Model : PageModelBase
{
  /// <summary>Holt oder setzt Springe zu.</summary>
  [Display(Name = "Springe zu", Description = "Springe zu")]
  public string? Springen0 { get; set; }

  /// <summary>Holt oder setzt Vater.</summary>
  [Display(Name = "Vater", Description = "Springe zum Vater")]
  public string? SpVater { get; set; }

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "Mutter", Description = "Springe zur Mutter")]
  public string? SpMutter { get; set; }

  /// <summary>Holt oder setzt 1. Kind.</summary>
  [Display(Name = "1. Kind", Description = "Springe zum 1. Kind")]
  public string? SpKind { get; set; }

  /// <summary>Holt oder setzt Aktualisieren.</summary>
  [Display(Name = "Aktualisieren", Description = "Aktualisieren")]
  public string? Refresh { get; set; }

  /// <summary>Holt oder setzt Schließen.</summary>
  [Display(Name = "Schließen", Description = "Schließen")]
  public string? Schliessen { get; set; }

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  public void SetMhrf(DialogTypeEnum mode)
  {
    if (mode == New || mode == Copy)
    {
      // Nummer = "";
    }
    SetMandatoryHiddenReadonly(nameof(Springen0), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpVater), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpMutter), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpKind), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Refresh), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Schliessen), false, false, false, false);
  }
}
