// <copyright file="SB220Model.cs" company="cwkuehl.de">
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
/// Model-Klasse für das Formular SB220 Drucken.
/// </summary>
[Serializable]
public class SB220Model : PageModelBase
{
  /// <summary>Holt oder setzt die Auswahlliste von Person.</summary>
  public List<ListItem>? AuswahlPerson { get; set; } = default!;

  /// <summary>Holt oder setzt Ahn.</summary>
  [Display(Name = "_Ahn", Description = "Stamm-Ahn für die Auswertung.")]
  [Required(ErrorMessage = "Ahn muss angegeben werden.")]
  public string? Person { get; set; }

  /// <summary>Holt oder setzt Generationen.</summary>
  [Display(Name = "_Generationen", Description = "Anzahl von Generationen")]
  [Required(ErrorMessage = "Generationen muss angegeben werden.")]
  [Range(1, 999, ErrorMessage = "Generationen muss zwischen 1 und 999 sein.")]
  public int Generation { get; set; }

  /// <summary>Holt oder setzt Vorfahren.</summary>
  [Display(Name = "_Vorfahren", Description = "Vorfahren-Liste")]
  public bool Vorfahren { get; set; }

  /// <summary>Holt oder setzt Mit Geschwistern.</summary>
  [Display(Name = "Mit _Geschwistern", Description = "Mit Geschwistern")]
  public bool Geschwister { get; set; }

  /// <summary>Holt oder setzt Nachfahren.</summary>
  [Display(Name = "_Nachfahren", Description = "Nachfahren-Liste")]
  public bool Nachfahren { get; set; }

  /// <summary>Holt oder setzt OK.</summary>
  [Display(Name = "_OK", Description = "Auswertungen erstellen")]
  public string? Ok { get; set; }

  /// <summary>Holt oder setzt Abbrechen.</summary>
  [Display(Name = "Abbre_chen", Description = "Dialog schließen")]
  public string? Abbrechen { get; set; }

  /// <summary>Setzt die Werte und Modi für das Model.</summary>
  /// <param name="mode">Betroffener Modus.</param>
  public void SetMhrf(DialogTypeEnum mode)
  {
    if (mode == New)
    {
      // Generation = 3;
    }
    SetMandatoryHiddenReadonly(nameof(Person), true, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Generation), true, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Vorfahren), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Geschwister), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Nachfahren), false, false, mode == Delete, false);
    SetMandatoryHiddenReadonly(nameof(Ok), false, false, false, mode == Delete);
    SetMandatoryHiddenReadonly(nameof(Abbrechen), false, false, false, false);
  }
}
