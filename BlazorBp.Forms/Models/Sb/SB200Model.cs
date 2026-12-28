// <copyright file="SB200Model.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace BlazorBp.Forms.Models.Sb;

using System.ComponentModel.DataAnnotations;
using BlazorSpa.Core.Base;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using static BlazorSpa.Core.Base.DialogTypeEnum;

/// <summary>
/// Model-Klasse für das Formular SB200 Ahnen.
/// </summary>
[Serializable]
public class SB200Model : PageModelBase
{
  /// <summary>Holt oder setzt Name.</summary>
  [Display(Name = "_Name", Description = "Selektions-Name")]
  public string? Name { get; set; }

  /// <summary>Holt oder setzt Vornamen.</summary>
  [Display(Name = "_Vornamen", Description = "Selektions-Vornamen")]
  public string? Vorname { get; set; }

  /// <summary>Holt oder setzt filtern.</summary>
  [Display(Name = "filtern", Description = "Sollen die Ahnen nach dem Namen gefiltert werden?")]
  public bool Filtern { get; set; }

  /// <summary>Holt oder setzt Springe zu.</summary>
  [Display(Name = "Springe zu", Description = "Springe zu")]
  public string? Springen0 { get; set; }

  /// <summary>Holt oder setzt Name.</summary>
  [Display(Name = "Name", Description = "Springe zu nächstem passenden Namen")]
  public string? SpName { get; set; }

  /// <summary>Holt oder setzt Vater.</summary>
  [Display(Name = "Vater", Description = "Springe zum Vater")]
  public string? SpVater { get; set; }

  /// <summary>Holt oder setzt Mutter.</summary>
  [Display(Name = "Mutter", Description = "Springe zur Mutter")]
  public string? SpMutter { get; set; }

  /// <summary>Holt oder setzt 1. Kind.</summary>
  [Display(Name = "1. Kind", Description = "Springe zum 1. Kind")]
  public string? SpKind { get; set; }

  /// <summary>Holt oder setzt Ehegatte.</summary>
  [Display(Name = "Ehegatte", Description = "Springe zum nächsten Ehegatten")]
  public string? SpEhegatte { get; set; }

  /// <summary>Holt oder setzt Geschwister.</summary>
  [Display(Name = "Geschwister", Description = "Springe zum nächsten Geschwister")]
  public string? SpGeschwister { get; set; }

  /// <summary>Holt oder setzt Familie.</summary>
  [Display(Name = "Familie", Description = "Springe zur Familie")]
  public string? SpFamilie { get; set; }

  /// <summary>Holt oder setzt Familien-Kind.</summary>
  [Display(Name = "Familien-Kind", Description = "Springe zum Familien-Kind")]
  public string? SpFamilienKind { get; set; }

  /// <summary>Holt oder setzt Drucken.</summary>
  [Display(Name = "Drucken", Description = "Drucken von Ahnen")]
  public string? Print { get; set; }

  /// <summary>Holt oder setzt Importieren und Exportieren.</summary>
  [Display(Name = "Importieren und Exportieren", Description = "Importieren und Exportieren")]
  public string? Floppy { get; set; }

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
      Name = "%%";
      Vorname = "%%";
    }
    SetMandatoryHiddenReadonly(nameof(Name), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Vorname), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Filtern), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Springen0), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpName), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpVater), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpMutter), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpKind), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpEhegatte), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpGeschwister), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpFamilie), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(SpFamilienKind), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Print), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Floppy), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Refresh), false, false, false, false);
    SetMandatoryHiddenReadonly(nameof(Schliessen), false, false, false, false);
  }
}
